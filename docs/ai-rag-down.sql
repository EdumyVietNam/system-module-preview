START TRANSACTION;

DROP TABLE ai.chunks;

DROP TABLE ai.reindex_jobs;

DROP TABLE ai.course_indexes;

DELETE FROM "__EFMigrationsHistory"
WHERE "MigrationId" = '20261019113526_AddAiRagSchema';

COMMIT;

