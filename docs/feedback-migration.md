# Feedback rating migration

Migration: 20261010070000_AddUniqueFeedbackRatings. This module owns the shared
schema; matching comment mappings in CourseManagementModule are synchronized.

Before applying, run docs/feedback-rating-audit.sql and export both rated-row
result sets. Review duplicate counts and reply ratings. Schedule migration while
feedback writes are paused: PostgreSQL takes locks while updating duplicates
and creating indexes. Use the normal EF database update workflow with the
System API startup project. APIs do not apply this migration automatically.

Up keeps the newest rated root for each user/item (CreatedAt DESC, Id DESC),
sets older duplicate/reply ratings to null, and adds conditional unique indexes.
Text, replies and deleted root ratings are preserved. Down drops only the indexes;
restoring normalized historical values requires the pre-migration export, so
roll back data before allowing new feedback writes. Never promise data rollback
from Down alone. Deploy schema, Course API and then frontend.

Backend FeedbackPostgresTests runs the migration SQL against temporary tables
in a unique schema on an explicitly configured isolated PostgreSQL instance.
It checks normalization, concurrent insertion conflicts, editing and deletion
followed by another rating. See CourseManagementModule/docs/feedback.md.
