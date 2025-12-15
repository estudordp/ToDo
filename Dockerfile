# =======================================================
# ETAPA 1: BUILD (Compilação e Publicação)
# Usa a imagem do SDK para compilar o código.
# =======================================================
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copia os arquivos de projeto (somente os necessários para a API)
COPY TodoApp.Domain/*.csproj TodoApp.Domain/
COPY TodoApp.Application/*.csproj TodoApp.Application/
COPY TodoApp.Infra/*.csproj TodoApp.Infra/
COPY TodoApp.Api/*.csproj TodoApp.Api/

# Restaura as dependências. Focamos no projeto da API, que puxará o restante.
# Isso evita o erro de projeto de testes não encontrado.
RUN dotnet restore TodoApp.Api/TodoApp.Api.csproj

# Copia o restante do código fonte
COPY . .

# Publica o projeto da API em modo Release.
RUN dotnet publish "TodoApp.Api/TodoApp.Api.csproj" -c Release -o /app/publish --no-restore /p:SelfContained=false


# =======================================================
# ETAPA 2: FINAL (Runtime)
# Usa a imagem ASP.NET Runtime.
# =======================================================
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# O Kestrel escuta na porta 8080
ENV ASPNETCORE_URLS=http://+:8080

# Copia o resultado da publicação da etapa anterior
COPY --from=build /app/publish .

# Define o ponto de entrada da aplicação
ENTRYPOINT ["dotnet", "TodoApp.Api.dll"]