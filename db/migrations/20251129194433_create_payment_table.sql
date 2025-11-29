-- migrate:up
CREATE TABLE "Payment" (
    "Id" SERIAL PRIMARY KEY,
    "ExternalId" VARCHAR(255) NOT NULL,
    "Status" VARCHAR(50) NOT NULL,
    "Provider" VARCHAR(100) NOT NULL,
    "GrossAmount" DECIMAL(18, 2) NOT NULL,
    "Fee" DECIMAL(7, 2) NOT NULL,
    "NetAmount" DECIMAL(18, 2) NOT NULL
);

-- migrate:down
DROP TABLE "Payment";
