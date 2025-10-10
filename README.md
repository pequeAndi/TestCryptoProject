# Blockchain History Service (BHS)

**Blockchain History Service** is a web service for tracking and storing blockchain data. The service retrieves information about blocks and transactions through the BlockCypher API and stores it in a database for further analysis.

## What the project does

- **Collects blockchain data** — retrieves information about blocks and transactions for Bitcoin, Ethereum, Litecoin, Dash
- **Stores in database** — all data is saved to PostgreSQL for further analysis
- **Supports webhooks** — can receive real-time notifications about new blocks
- **Caches data** — uses Redis to speed up operations
- **Ready for deployment** — fully containerized with Docker

## Project Architecture

```
BHS.WebAPI/          # Main Web API
BHS.Application/      # Business logic (CQRS + MediatR)
BHS.Domain/          # Data models and entities
BHS.Persistence/     # Database operations (Entity Framework)
BHS.BlockCypher/     # BlockCypher API integration
BHS.Shared/          # Shared utilities
```

## Requirements

- .NET 8.0 SDK
- Docker and Docker Compose
- BlockCypher API token (optional for development)

## Quick Start

### Option 1: Docker Compose (Recommended)

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd TestCryptoProject3
   ```

2. **Start all services with one command:**
   ```bash
   docker compose up -d
   ```

3. **Check that everything works:**
   - API: http://localhost:8080
   - Swagger: http://localhost:8080/swagger
   - Database: localhost:5432
   - Redis: localhost:6379

### Option 2: Local Development

1. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

2. **Update database:**
   ```bash
   cd BHS.WebAPI
   dotnet ef database update --project ../BHS.Persistence
   ```

3. **Run the application:**
   ```bash
   # Development mode (default)
   dotnet run --project BHS.WebAPI
   
   # Or specify profile explicitly
   dotnet run --project BHS.WebAPI --launch-profile Development
   
   # HTTPS only
   dotnet run --project BHS.WebAPI --launch-profile Development-HTTPS
   ```

4. **Check that everything works:**
   - API: http://localhost:5236
   - Swagger: http://localhost:5236/swagger
   - Database: SQLite file (My.db)

## Configuration

### Runtime Profiles

The project includes several runtime profiles for different environments:

| Profile | Environment | Ports | Database | WebHooks | Description |
|---------|-------------|-------|----------|----------|-------------|
| `Development` | Development | 5236, 7178 | SQLite | Disabled | Local development with SQLite |
| `Development-HTTPS` | Development | 7178 | SQLite | Disabled | HTTPS-only development |
| `Staging` | Staging | 5000, 5001 | PostgreSQL | Enabled | Staging environment |
| `Production` | Production | 5000, 5001 | PostgreSQL | Enabled | Production environment |
| `Docker` | Production | 8080, 8081 | PostgreSQL | Enabled | Docker containerized |

**Run with specific profile:**
```bash
# Development (default)
dotnet run --project BHS.WebAPI

# Staging
dotnet run --project BHS.WebAPI --launch-profile Staging

# Production
dotnet run --project BHS.WebAPI --launch-profile Production

# Docker
dotnet run --project BHS.WebAPI --launch-profile Docker
```

### Environment Variables

Create a `.env` file in the project root:

```env
# BlockCypher API (get from https://www.blockcypher.com/dev/)
BLOCKCYPHER_TOKEN=your-token-here

# URL for webhooks (your domain)
WEBHOOK_BASE_URL=https://your-domain.com

# Database (for Docker)
POSTGRES_DB=blockchain_history
POSTGRES_USER=bhs_user
POSTGRES_PASSWORD=your-secure-password
```

### BlockCypher API Setup

1. Register at https://www.blockcypher.com/dev/
2. Get your API token
3. Set the token in the `BLOCKCYPHER_TOKEN` variable

## API Usage

### Main Endpoints

- **GET** `/api/blocks` — get list of blocks
- **GET** `/api/blocks/{height}` — get block by height
- **GET** `/api/transactions` — get list of transactions
- **GET** `/api/transactions/{hash}` — get transaction by hash
- **GET** `/api/history` — get history with filters

### Request Examples

**For Docker (port 8080):**
```bash
# Get latest Bitcoin block
curl "http://localhost:8080/api/blocks/latest?blockchainType=Bitcoin"

# Get block by height
curl "http://localhost:8080/api/blocks/800000?blockchainType=Bitcoin"
```

**For Local Development (port 5236):**
```bash
# Get latest Bitcoin block
curl "http://localhost:5236/api/blocks/latest?blockchainType=Bitcoin"

# Get block by height
curl "http://localhost:5236/api/blocks/800000?blockchainType=Bitcoin"
```

## Supported Blockchains

- **Bitcoin (BTC)** — mainnet
- **Ethereum (ETH)** — mainnet  
- **Litecoin (LTC)** — mainnet
- **Dash (DASH)** — mainnet

## Development

### Command Structure

The project uses CQRS pattern with MediatR:

- **Commands** — for data modification (e.g., `FetchBlockCommand`)
- **Queries** — for data retrieval (e.g., `GetBlocksQuery`)
- **Handlers** — command and query handlers

### Adding New Blockchain

1. Add type to `BHS.Domain/Enums/BlockchainType.cs`
2. Update `BlockCypherConstants.cs` with network URL
3. Add mapping in `MappingProfile.cs`

### Database Operations

```bash
# Create new migration
cd BHS.WebAPI
dotnet ef migrations add AddNewFeature --project ../BHS.Persistence

# Apply migrations
dotnet ef database update --project ../BHS.Persistence

# Rollback migration
dotnet ef database update PreviousMigration --project ../BHS.Persistence
```

## Production Deployment

### 1. Server Setup

```bash
# Install Docker and Docker Compose
curl -fsSL https://get.docker.com -o get-docker.sh
sh get-docker.sh

# Clone the project
git clone <repository-url>
cd TestCryptoProject3
```

### 2. Environment Configuration

Create `.env` file with production settings:

```env
BLOCKCYPHER_TOKEN=your-production-token
WEBHOOK_BASE_URL=https://your-domain.com
POSTGRES_PASSWORD=very-secure-password
```

### 3. Launch

```bash
# Start in background
docker compose up -d

# Check status
docker compose ps

# View logs
docker compose logs -f
```

### 4. Monitoring

```bash
# Health check
curl http://localhost:8080/health

# View logs
docker compose logs -f bhs.webapi

# Restart service
docker compose restart bhs.webapi
```

## Troubleshooting

### Issue: Database connection failed

```bash
# Check if PostgreSQL is running
docker compose ps postgres

# View database logs
docker compose logs postgres

# Recreate database
docker compose down -v
docker compose up -d
```

### Issue: BlockCypher API returns 429 (Too Many Requests)

- Check that you're using the correct token
- Increase delays between requests in settings
- Consider upgrading your BlockCypher plan

### Issue: Application won't start

```bash
# Check logs
docker compose logs bhs.webapi

# Rebuild image
docker compose build --no-cache bhs.webapi
docker compose up -d
```

## Useful Commands

```bash
# Stop all services
docker compose down

# Stop and remove data
docker compose down -v

# Rebuild and start
docker compose up --build -d

# View resource usage
docker stats

# Connect to database
docker exec -it bhs-postgres psql -U bhs_user -d blockchain_history
```
