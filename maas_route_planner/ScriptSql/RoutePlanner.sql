CREATE TABLE public."RPClient" (
    "RPClientId" SERIAL PRIMARY KEY,
    "Name" CHARACTER VARYING(50) NOT NULL,
    "ClientId" CHARACTER VARYING(50) UNIQUE NOT NULL,
    "ClientSecret" CHARACTER VARYING(50) NOT NULL,
    "Enabled" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreateDate" TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

COMMENT ON TABLE public."RPClient" IS 'Tabla maestro de identificación de clientes';
COMMENT ON COLUMN public."RPClient"."RPClientId" IS 'Ientificador autogenerado';
COMMENT ON COLUMN public."RPClient"."Name" IS 'Nombre del cliente';
COMMENT ON COLUMN public."RPClient"."ClientId" IS 'Identificador único del cliente';
COMMENT ON COLUMN public."RPClient"."ClientSecret" IS 'Contraseña secreta del cliente';
COMMENT ON COLUMN public."RPClient"."Enabled" IS 'Estado de activación del cliente';
COMMENT ON COLUMN public."RPClient"."CreateDate" IS 'Fecha de creación del registro';


CREATE TABLE public."RPCustomerFavoritePlace" (
    "RPCustomerFavoritePlaceId" SERIAL PRIMARY KEY,
    "CognitoUserId" CHARACTER VARYING(50) NOT NULL,
    "PlaceName" CHARACTER VARYING(50) NOT NULL,
    "PlaceAddress" CHARACTER VARYING(150) NOT NULL,
    "Latitude" DOUBLE PRECISION NOT NULL DEFAULT 0,
    "Longitude" DOUBLE PRECISION NOT NULL DEFAULT 0,
    "CreateDate" TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "PlaceImagePath" CHARACTER VARYING(250)  NULL,
    "RPClientId" INT, CONSTRAINT fk_rpclient
                      FOREIGN KEY ("RPClientId") REFERENCES public."RPClient"("RPClientId")
                      ON DELETE NO ACTION
);



COMMENT ON TABLE public."RPCustomerFavoritePlace" IS 'Esta tabla almacena información sobre: Lugares favoritos de usuario.';
COMMENT ON COLUMN public."RPCustomerFavoritePlace"."RPCustomerFavoritePlaceId" IS 'Identificador autogenerado para cada registro.';
COMMENT ON COLUMN public."RPCustomerFavoritePlace"."CognitoUserId" IS 'Identificador del usuario.';
COMMENT ON COLUMN public."RPCustomerFavoritePlace"."PlaceName" IS 'Nombre del favorito.';
COMMENT ON COLUMN public."RPCustomerFavoritePlace"."PlaceAddress" IS 'Direccion del favorito.';
COMMENT ON COLUMN public."RPCustomerFavoritePlace"."Latitude" IS 'Latitud del lugar.';
COMMENT ON COLUMN public."RPCustomerFavoritePlace"."Longitude" IS 'Longitud del lugar.';
COMMENT ON COLUMN public."RPCustomerFavoritePlace"."CreateDate" IS 'Fecha de creacion del registro.';
COMMENT ON COLUMN public."RPCustomerFavoritePlace"."RPClientId" IS 'Identificador de tercero que consume el servicio.';
COMMENT ON COLUMN public."RPCustomerFavoritePlace"."PlaceImagePath" IS 'Ruta del imagen dentro del S3.';


CREATE TABLE public."RPCustomerTrip" (
    "RPCustomerTripId" SERIAL PRIMARY KEY,
    "CognitoUserId" CHARACTER VARYING(50) NOT NULL,
    "TripName" CHARACTER  VARYING(50) NOT NULL,
    "TripAddress" CHARACTER VARYING(150) NOT NULL,
    "Latitude" DOUBLE PRECISION NOT NULL DEFAULT 0,
    "Longitude" DOUBLE PRECISION NOT NULL DEFAULT 0,
    "CreateDate" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "RPClientId" INT, CONSTRAINT fk_rpclient
                      FOREIGN KEY ("RPClientId") REFERENCES public."RPClient"("RPClientId")
                      ON DELETE NO ACTION
);

COMMENT ON TABLE public."RPCustomerTrip" IS 'Esta tabla almacena información sobre: Viajes del usuario.';
COMMENT ON COLUMN public."RPCustomerTrip"."RPCustomerTripId" IS 'Identificador autogenerado para cada registro.';
COMMENT ON COLUMN public."RPCustomerTrip"."CognitoUserId" IS 'Identificador del usuario.';
COMMENT ON COLUMN public."RPCustomerTrip"."TripName" IS 'Nombre del favorito.';
COMMENT ON COLUMN public."RPCustomerTrip"."TripAddress" IS 'Direccion del viaje.';
COMMENT ON COLUMN public."RPCustomerTrip"."Latitude" IS 'Latitud del viaje.';
COMMENT ON COLUMN public."RPCustomerTrip"."Longitude" IS 'Longitud del lugar.';
COMMENT ON COLUMN public."RPCustomerTrip"."CreateDate" IS 'Fecha de creacion del registro.';
COMMENT ON COLUMN public."RPCustomerTrip"."RPClientId" IS 'Identificador de tercero que consume el servicio.';


CREATE TABLE public."RPOrchestratorSessionToken" (
    "CodeId" character varying(64) PRIMARY KEY,
    "Product" character varying(128),
    "Scope" character varying(256),
    "Token" character varying(2048),
    "CreateDate" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Comentarios
COMMENT ON TABLE public."RPOrchestratorSessionToken" IS 'Tabla maestro para tokens Route Planner segun ambito';
COMMENT ON COLUMN public."RPOrchestratorSessionToken"."CodeId" IS 'Codigo primario MaasPay';
COMMENT ON COLUMN public."RPOrchestratorSessionToken"."Scope" IS 'Ambito Api Route Planner';
COMMENT ON COLUMN public."RPOrchestratorSessionToken"."Token" IS 'Token segun ambito';
COMMENT ON COLUMN public."RPOrchestratorSessionToken"."Product" IS 'Producto Api Route Planner';
COMMENT ON COLUMN public."RPOrchestratorSessionToken"."CreateDate" IS 'Fecha de creacion del registro';



select * from "RPClient"

select * from "RPCustomerFavoritePlace"

select * from "RPCustomerTrip"

select * from "RPOrchestratorSessionToken"

--truncate table "RPClient"  restart identity
--insert into "RPClient" ("Name","ClientId","ClientSecret","Enabled")values ('MaasPay','99E9AEE3-12BB-4EED-BE31-9345966A9D4B','FFB6E441-5F00-4903-A8E1-D931DBAE1E9F',true)
--insert into "RPClient" ("Name","ClientId","ClientSecret","Enabled")values ('DavidPlata','33E9AEE3-12BB-4EED-BE31-9345966A9D4B','AAB6E441-5F00-4903-A8E1-C931DBAE1E9A',true)

 insert into "RPOrchestratorSessionToken"("CodeId","Product","Scope","Token") VALUES ('MaasRoutePlannerBoard','Board','BoardPolicy','aaaa');
 insert into "RPOrchestratorSessionToken"("CodeId","Product","Scope","Token") VALUES ('MaasRoutePlannerCustomer','Customer','CustomerPolicy','aaaa');
 insert into "RPOrchestratorSessionToken"("CodeId","Product","Scope","Token") VALUES ('MaasRoutePlannerGis','Gis','GisPolicy','aaaa');
 insert into "RPOrchestratorSessionToken"("CodeId","Product","Scope","Token") VALUES ('MaasRoutePlannerInformation','Information','InformationPolicy','aaaa');
 insert into "RPOrchestratorSessionToken"("CodeId","Product","Scope","Token") VALUES ('MaasRoutePlannerLocation','Location','LocationPolicy','aaaa');
 insert into "RPOrchestratorSessionToken"("CodeId","Product","Scope","Token") VALUES ('MaasRoutePlannerTrip','Trip','TripPolicy','aaaa');
 insert into "RPOrchestratorSessionToken"("CodeId","Product","Scope","Token") VALUES ('MaasRoutePlannerGtfs','Gtfs','GtfsPolicy','aaaa');