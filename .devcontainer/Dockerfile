FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine

ENV PNPM_VERSION "8.15.6"

# Install 7zip, git, nodejs, curl, bash and process tools
RUN apk add --no-cache git nodejs p7zip procps libgdiplus curl bash coreutils jq

# Install pnpm
RUN set -eux; \
  curl -fsSL "https://github.com/pnpm/pnpm/releases/download/v${PNPM_VERSION}/pnpm-linuxstatic-x64" -o /bin/pnpm; \
  chmod +x /bin/pnpm;

# Trouble brewing
RUN rm /etc/ssl/openssl.cnf

# add dotnet tools to path to pick up fake and paket installation
ENV PATH="/root/.dotnet/tools:${PATH}"

# Copy endpoint specific user settings into container to specify
# .NET Core should be used as the runtime.
COPY settings.vscode.json /root/.vscode-remote/data/Machine/settings.json

