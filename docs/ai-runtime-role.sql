-- Run explicitly as the migration owner AFTER the AI schema migration.
-- This script never sets or stores a password. Use psql \password interactively.
\set ON_ERROR_STOP on
BEGIN;
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname='edumy_ai_runtime') THEN
        CREATE ROLE edumy_ai_runtime LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOREPLICATION NOBYPASSRLS;
    END IF;
    IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname='edumy_ai_runtime'
               AND (rolsuper OR rolcreatedb OR rolcreaterole OR rolreplication OR rolbypassrls)) THEN
        RAISE EXCEPTION 'Existing AI runtime role has excessive privileges; review separately';
    END IF;
END $$;
GRANT CONNECT ON DATABASE :DBNAME TO edumy_ai_runtime;
GRANT USAGE ON SCHEMA public, ai TO edumy_ai_runtime;
GRANT SELECT ON public."Courses", public."CourseSections", public."Lessons", public."Articles" TO edumy_ai_runtime;
GRANT SELECT, INSERT, UPDATE, DELETE ON ai.course_indexes, ai.chunks, ai.reindex_jobs TO edumy_ai_runtime;
GRANT SELECT, INSERT, UPDATE, DELETE ON ai.chat_sessions, ai.chat_history TO edumy_ai_runtime;
ALTER ROLE edumy_ai_runtime SET search_path = pg_catalog, public, ai;
DO $$
BEGIN
    IF has_schema_privilege('edumy_ai_runtime','public','CREATE')
       OR has_schema_privilege('edumy_ai_runtime','ai','CREATE') THEN
        RAISE EXCEPTION 'AI role inherits schema CREATE; review ownership/PUBLIC grants separately';
    END IF;
    IF EXISTS (
        SELECT 1 FROM pg_class c JOIN pg_namespace n ON n.oid=c.relnamespace
        WHERE c.relkind IN ('r','p','v','m','f') AND n.nspname NOT IN ('pg_catalog','information_schema')
          AND n.nspname NOT LIKE 'pg_toast%%' AND n.nspname NOT LIKE 'pg_temp%%'
          AND NOT (n.nspname='ai' AND c.relname IN ('course_indexes','chunks','reindex_jobs','chat_sessions','chat_history'))
          AND ((n.nspname='public' AND c.relname IN ('Courses','CourseSections','Lessons','Articles')
                AND has_table_privilege('edumy_ai_runtime',c.oid,'INSERT,UPDATE,DELETE,TRUNCATE'))
            OR (NOT (n.nspname='public' AND c.relname IN ('Courses','CourseSections','Lessons','Articles'))
                AND has_table_privilege('edumy_ai_runtime',c.oid,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE')))
    ) THEN
        RAISE EXCEPTION 'AI role inherits unrelated table privileges; review grants separately';
    END IF;
END $$;
COMMIT;
