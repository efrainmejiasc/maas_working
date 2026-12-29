FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
ENV TZ=America/Bogota
ENV ASPNETCORE_URLS=http://+:5010
WORKDIR /app
EXPOSE 5010

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "Vettica.Maas.App.PWPaymentsCard.Api/Vettica.Maas.App.PWPaymentsCard.Api.csproj"
COPY . .
WORKDIR "/src/Vettica.Maas.App.PWPaymentsCard.Api"
RUN dotnet build "Vettica.Maas.App.PWPaymentsCard.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Vettica.Maas.App.PWPaymentsCard.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false


FROM base AS final
ARG AWS_ACCESS_KEY_ID
ARG AWS_SECRET_ACCESS_KEY
ARG AWS_DEFAULT_REGION=us-east-1
ARG AWS_DEFAULT_OUTPUT=json
ARG AWS_APPSETTINGS_FILE
WORKDIR /app
COPY --from=publish /app/publish .
RUN apt update
RUN apt install unzip -y
RUN apt install curl -y
RUN curl "https://awscli.amazonaws.com/awscli-exe-linux-x86_64.zip" -o "awscliv2.zip"
RUN unzip awscliv2.zip
RUN ./aws/install
RUN aws configure set aws_access_key_id $AWS_ACCESS_KEY_ID
RUN aws configure set aws_secret_access_key $AWS_SECRET_ACCESS_KEY
RUN aws configure set default.region $AWS_DEFAULT_REGION
RUN aws configure set default.output $AWS_DEFAULT_OUTPUT
RUN rm -rf /app/appsettings.*
RUN aws s3 cp $AWS_APPSETTINGS_FILE /app/appsettings.json
ENTRYPOINT ["dotnet", "Vettica.Maas.App.PWPaymentsCard.Api.dll"]