-- migrate:up
ALTER TABLE "Payment" DROP COLUMN "NetAmount";

-- migrate:down
ALTER TABLE "Payment" ADD "NetAmount" DECIMAL(18, 2) NOT NULL DEFAULT 0;
