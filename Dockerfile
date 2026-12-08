# syntax=docker/dockerfile:1
FROM node:24-bookworm-slim AS node
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

COPY --from=node /usr/local/bin/node /usr/local/bin/node
COPY --from=node /usr/local/lib/node_modules/npm /usr/local/lib/node_modules/npm
RUN ln -s ../lib/node_modules/npm/bin/npm-cli.js /usr/local/bin/npm

WORKDIR /src
COPY HrPortal.Web/ ./
RUN --mount=type=cache,target=/root/.nuget/packages \
    npm install && dotnet publish -c Release -r linux-x64 --self-contained false -o /publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /publish/ ./
EXPOSE 10000
CMD ["sh", "-c", "exec dotnet HrPortal.Web.dll --urls http://0.0.0.0:${PORT:-10000}"]
