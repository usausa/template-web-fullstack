# Template project for full-stack Web

[Template](https://usausa.github.io/template/) project for full-stack Web.

# ✅ Implement

| Category | Feature |
| --- | --- |
| API | Same as template-web-api / PostgreSQL (Npgsql) |
| Aspire | AppHost / PostgreSQL / Data initializer / pgweb / Valkey / YARP gateway (2 API instances, round robin) |
| Cache | HybridCache (memory + Valkey) / Output cache (Valkey) |
| Test | Integration (Testcontainers) |

# 🚧 Pending

| Category | Feature |
| --- | --- |
| Front end | Blazor WASM (candidate) |

# 📚 Docs

The documents in `docs` are in Japanese.

| Document | Contents |
| --- | --- |
| [architecture.md](docs/architecture.md) | Structure, running (initializer, YARP, caches), and differences from template-web-api |
| [tests.md](docs/tests.md) | Integration tests (Testcontainers) |
| [notes.md](docs/notes.md) | Prometheus port |

# 🔗 Related Projects

| Project | Description |
| --- | --- |
| [template-web-api](https://github.com/usausa/template-web-api) | Web API template (Minimal API) |
| [template-web-mvc](https://github.com/usausa/template-web-mvc) | ASP.NET Core MVC template with Identity and passkeys |
| [template-blazor-server](https://github.com/usausa/template-blazor-server) | Blazor Server application template |
| [template-blazor-wasm](https://github.com/usausa/template-blazor-wasm) | Blazor WebAssembly + ASP.NET Core API template |
| [template-grpc-server](https://github.com/usausa/template-grpc-server) | gRPC server template |

# 📦 My Libraries

| Library | Description |
| --- | --- |
| [Usa.Smart.Data.Accessor](https://github.com/usausa/Smart-Net-Data-Accessor) | Source generator based data accessor |
| [Usa.Smart.Mapper](https://github.com/usausa/Smart-Net-Mapper) | Object mapper |
| [MiniDataProfiler](https://github.com/usausa/mini-data-profiler) | SQL profiler |
| [BunnyTail.CommonCode](https://github.com/usausa/bunnytail-common-code) | Common code generator |
| [BunnyTail.ServiceRegistration](https://github.com/usausa/bunnytail-service-registration) | Service registration generator |
