START TRANSACTION;


DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261019113526_AddAiRagSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'ai') THEN
            CREATE SCHEMA ai;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261019113526_AddAiRagSchema') THEN
    CREATE EXTENSION IF NOT EXISTS vector;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261019113526_AddAiRagSchema') THEN
    CREATE TABLE ai.course_indexes (
        course_id integer NOT NULL,
        generation_id uuid NOT NULL,
        status character varying(16) NOT NULL,
        is_active boolean NOT NULL DEFAULT FALSE,
        source_fingerprint character varying(64) NOT NULL,
        embedding_model character varying(200) NOT NULL,
        embedding_digest character varying(64) NOT NULL,
        embedding_dimension integer NOT NULL DEFAULT 768,
        normalization_version character varying(64) NOT NULL,
        chunking_version character varying(64) NOT NULL,
        prefix_version character varying(64) NOT NULL,
        created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
        updated_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
        CONSTRAINT "PK_course_indexes" PRIMARY KEY (course_id, generation_id),
        CONSTRAINT ck_course_indexes_active_ready CHECK (NOT is_active OR status = 'ready'),
        CONSTRAINT ck_course_indexes_course CHECK (course_id > 0),
        CONSTRAINT ck_course_indexes_dimension CHECK (embedding_dimension = 768),
        CONSTRAINT ck_course_indexes_status CHECK (status IN ('building','ready','failed','interrupted'))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261019113526_AddAiRagSchema') THEN
    CREATE TABLE ai.chunks (
        id uuid NOT NULL,
        course_id integer NOT NULL,
        generation_id uuid NOT NULL,
        source_type character varying(24) NOT NULL,
        source_id integer NOT NULL,
        section_id integer,
        lesson_id integer,
        chunk_index integer NOT NULL,
        course_title text NOT NULL,
        section_title text,
        lesson_title text,
        heading text,
        content text NOT NULL,
        content_hash character varying(64) NOT NULL,
        embedding vector(768) NOT NULL,
        created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
        CONSTRAINT "PK_chunks" PRIMARY KEY (id),
        CONSTRAINT ck_chunks_content CHECK (length(btrim(content)) > 0),
        CONSTRAINT ck_chunks_source CHECK (source_id > 0 AND chunk_index >= 0),
        CONSTRAINT ck_chunks_source_type CHECK (source_type IN ('course_metadata','section_metadata','lesson_metadata','article')),
        CONSTRAINT "FK_chunks_course_indexes_course_id_generation_id" FOREIGN KEY (course_id, generation_id) REFERENCES ai.course_indexes (course_id, generation_id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261019113526_AddAiRagSchema') THEN
    CREATE TABLE ai.reindex_jobs (
        id uuid NOT NULL,
        course_id integer NOT NULL,
        generation_id uuid NOT NULL,
        status character varying(16) NOT NULL,
        source_count integer NOT NULL,
        chunk_count integer NOT NULL,
        created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
        started_at timestamp with time zone,
        finished_at timestamp with time zone,
        error_code character varying(100),
        CONSTRAINT "PK_reindex_jobs" PRIMARY KEY (id),
        CONSTRAINT ck_reindex_jobs_counts CHECK (source_count >= 0 AND chunk_count >= 0),
        CONSTRAINT ck_reindex_jobs_status CHECK (status IN ('queued','running','completed','failed','interrupted')),
        CONSTRAINT "FK_reindex_jobs_course_indexes_course_id_generation_id" FOREIGN KEY (course_id, generation_id) REFERENCES ai.course_indexes (course_id, generation_id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261019113526_AddAiRagSchema') THEN
    CREATE INDEX ix_chunks_course_generation ON ai.chunks (course_id, generation_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261019113526_AddAiRagSchema') THEN
    CREATE UNIQUE INDEX ux_chunks_source_position ON ai.chunks (course_id, generation_id, source_type, source_id, chunk_index);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261019113526_AddAiRagSchema') THEN
    CREATE UNIQUE INDEX ux_course_indexes_active_course ON ai.course_indexes (course_id) WHERE is_active;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261019113526_AddAiRagSchema') THEN
    CREATE INDEX ix_reindex_jobs_course_generation ON ai.reindex_jobs (course_id, generation_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261019113526_AddAiRagSchema') THEN
    CREATE INDEX ix_reindex_jobs_status_created ON ai.reindex_jobs (status, created_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261019113526_AddAiRagSchema') THEN
    CREATE UNIQUE INDEX ux_reindex_jobs_in_progress ON ai.reindex_jobs (course_id) WHERE status IN ('queued','running');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261019113526_AddAiRagSchema') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261019113526_AddAiRagSchema', '8.0.14');
    END IF;
END $EF$;
COMMIT;

