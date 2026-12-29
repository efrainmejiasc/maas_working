 
 
select * from "BankcoPaySessionToken" 

CREATE TABLE public."BankcoPaySessionToken" (
    "CodeId" character varying(64) PRIMARY KEY,
    "Product" character varying(128),
    "Scope" character varying(256),
    "Token" character varying(2048),
    "CreateDate" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP
);
ALTER TABLE public."BankcoPaySessionToken" OWNER TO postgres;
GRANT INSERT, UPDATE, DELETE ON public."BankcoPaySessionToken" TO postgres;
--
COMMENT ON TABLE public."BankcoPaySessionToken" IS 'Tabla maestro para tokens BALM segun ambito';
COMMENT ON COLUMN public."BankcoPaySessionToken"."CodeId" IS 'Codgo primario MaasPay';
COMMENT ON COLUMN public."BankcoPaySessionToken"."Scope" IS 'Ambito Api Bancolombia';
COMMENT ON COLUMN public."BankcoPaySessionToken"."Token" IS 'Token segun ambito';
COMMENT ON COLUMN public."BankcoPaySessionToken"."Product" IS 'Producto Api Bancolombia';
COMMENT ON COLUMN public."BankcoPaySessionToken"."CreateDate" IS 'Fecha de creacion del registro';

INSERT INTO public."BankcoPaySessionToken" ("CodeId","Product","Scope") VALUES ('MaasPayProductManagement','ProductManagement','ScopeProductManagement');
INSERT INTO public."BankcoPaySessionToken" ("CodeId","Product","Scope") VALUES ('MaasPaySyncRetrieveTerms','WalletSyncingRetrieveTerms','ScopeWalletSyncRetrieveTerms');
INSERT INTO public."BankcoPaySessionToken" ("CodeId","Product","Scope") VALUES ('MaasPaySyncRegisterTerms','WalletSyncingRegisterTerms','ScopeWalletSyncRegisterTerms');
INSERT INTO public."BankcoPaySessionToken" ("CodeId","Product","Scope") VALUES ('MaasPaySyncCustomer','WalletSyncingCustomer','ScopeWalletSyncCustomer');
INSERT INTO public."BankcoPaySessionToken" ("CodeId","Product","Scope") VALUES ('MaasPaySyncWallet','WalletSyncing','ScopeWalletSync');
INSERT INTO public."BankcoPaySessionToken" ("CodeId","Product","Scope") VALUES ('MaasPayWalletInformation','WalletInformation','ScopeWalletInformation');
INSERT INTO public."BankcoPaySessionToken" ("CodeId","Product","Scope") VALUES ('MaasPayCashIn','CashIn','ScopeCashIn');
INSERT INTO public."BankcoPaySessionToken" ("CodeId","Product","Scope") VALUES ('MaasPayCashOut', 'CashOut', 'ScopeCashOut');
INSERT INTO public."BankcoPaySessionToken" ("CodeId","Product","Scope") VALUES ('MaasPayFinancialInstitutions','FinancialInstitutions','ScopeFinancialInstitutions');
INSERT INTO public."BankcoPaySessionToken" ("CodeId","Product","Scope") VALUES ('MaasPaySecurityCodeGenerateAndSend', 'SecurityCodeGenerateAndSend', 'ScopeSecurityCodeGenerateAndSend');
INSERT INTO public."BankcoPaySessionToken" ("CodeId","Product","Scope") VALUES ('MaasPaySecurityCodeValidate', 'SecurityCodeValidate', 'ScopeSecurityCodeValidate');
INSERT INTO public."BankcoPaySessionToken" ("CodeId","Product","Scope") VALUES ('MaasPayWalletPayments','WalletPayments','ScopeWalletPayments');
INSERT INTO public."BankcoPaySessionToken" ("CodeId","Product","Scope") VALUES ('MaasPayRsiRenew','RsiRenew','ScopeRsiRenew');
---
ALTER TABLE public."BankcoUserWallet"
ADD COLUMN "NumberMasked" character varying(50);
COMMENT ON COLUMN public."BankcoUserWallet"."NumberMasked" IS 'Numero de telefono enmascarado que retorna Bancolombia';

ALTER TABLE public."BankcoUserWallet"
ALTER COLUMN "NumberMasked" SET DATA TYPE character varying(50) null;

--///////////////////////////////////////////////////////////////////////////////////////
ALTER TABLE public."BankcoWalletPayment"
add COLUMN "CodeHttpResponse" character varying(10) null;

ALTER TABLE public."BankcoWalletPayment"
add  COLUMN "ResponseMessage"  character varying(8000) null;

COMMENT ON COLUMN public."BankcoWalletPayment"."CodeHttpResponse" IS 'Codigo de respuestata HTTP';
COMMENT ON COLUMN public."BankcoWalletPayment"."ResponseMassage" IS 'Mensaje de respuesta de la solicitud';
--/////////////////////////////////////////////


CREATE TABLE public."BankcoUserWallet" (
    "IdUserWallet" serial PRIMARY KEY  UNIQUE,
    "FirmwareMobile" character varying(128) NOT NULL,
    "Name" character varying(100),
    "SurName" character varying(100),
    "DocumentType" character varying(20),
    "DocumentNumber" character varying(25),
    "BirthDate" timestamptz,
    "Email" character varying(100) NOT NULL, 
    "PhoneNumber" character varying(25),
    "ProductTermsVersion" smallint,
    "EnrollmentKey" character varying(1024),
    "Key" character varying(1024),
    "RelationShipId" character varying(100),
    "Syncronization" boolean NOT NULL, 
    "CreateDate" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UserEnabled"  boolean NOT NULL,
    "PinPassword"  character varying(1024),
);
ALTER TABLE public."BankcoUserWallet" OWNER TO postgres;
GRANT INSERT, UPDATE, DELETE ON public."BankcoUserWallet" TO postgres;
--
CREATE INDEX "BankcoUserWallet_key_idx" ON public."BankcoUserWallet" USING HASH ("FirmwareMobile");
COMMENT ON INDEX public."BankcoUserWallet_key_idx" IS 'Indice sobre la tabla BankcoUserWallet que permite busquedas optmizadas por FirmwareMobile';
CREATE INDEX "BankcoUserWallet_ident_idx" ON public."BankcoUserWallet" USING HASH ("DocumentNumber");
COMMENT ON INDEX public."BankcoUserWallet_ident_idx" IS 'Indice sobre la tabla BankcoUserWallet que permite busquedas optmizadas por DocumentNumber';
--
COMMENT ON TABLE public."BankcoUserWallet" IS 'Tabla de usuarios de BALM';
COMMENT ON COLUMN public."BankcoUserWallet"."FirmwareMobile" IS 'Número de firmware móvil';
COMMENT ON COLUMN public."BankcoUserWallet"."Name" IS 'Primer nombre';
COMMENT ON COLUMN public."BankcoUserWallet"."SurName" IS 'Primer apellido';
COMMENT ON COLUMN public."BankcoUserWallet"."DocumentType" IS 'Tipo de documento';
COMMENT ON COLUMN public."BankcoUserWallet"."DocumentNumber" IS 'Numero de documento';
COMMENT ON COLUMN public."BankcoUserWallet"."BirthDate" IS 'Fecha Nacimiento';
COMMENT ON COLUMN public."BankcoUserWallet"."Email" IS 'Dirección de correo electronico';
COMMENT ON COLUMN public."BankcoUserWallet"."PhoneNumber" IS 'Numero de telefono';
COMMENT ON COLUMN public."BankcoUserWallet"."ProductTermsVersion" IS 'Version de terminos y condiciones';
COMMENT ON COLUMN public."BankcoUserWallet"."EnrollmentKey" IS 'Llave de enrolamiento';
COMMENT ON COLUMN public."BankcoUserWallet"."Key" IS 'Session Token';
COMMENT ON COLUMN public."BankcoUserWallet"."RelationShipId" IS 'Id de relacion BALM-MaasPay';
COMMENT ON COLUMN public."BankcoUserWallet"."Syncronization" IS 'Operacion de sincronizacion exitosa';
COMMENT ON COLUMN public."BankcoUserWallet"."CreateDate" IS 'Fecha de creacion del registro';
COMMENT ON COLUMN public."BankcoUserWallet"."UserEnabled" IS 'Usuario activo o no activo';
COMMENT ON COLUMN public."BankcoUserWallet"."PinPassword" IS 'Clave Cifrada';
COMMENT ON COLUMN public."BankcoUserWallet"."NumberMasked" IS 'Numero de telefono enmascarado que retorna Bancolombia';
COMMENT ON COLUMN public."BankcoUserWallet"."EnabledTransaction" IS 'Campo para validar si el usuario puede realizar transacciones contra bancolombia';
---
ALTER TABLE public."BankcoWalletPayment"
ADD COLUMN "TrackingIdBankco" character varying(255);

CREATE TABLE public."BankcoWalletPayment" (
    "IdWalletPayment" serial PRIMARY KEY,
    "FirmwareMobile" character varying(128) NOT NULL,
    "CreateDate" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CancelDate" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "VoidedTransaction" boolean NOT NULL,
    "RelationShipId" character varying(255),
    "AccountTypeDestination" character varying(255),
    "AccountNumberDestination" character varying(255),
    "Amount" double precision NOT NULL ,
    "TrackingId" character varying(255) NOT NULL ,
    "DescriptionTransaction" character varying(255),
    "MessageId" character varying(255),
    "MessageIdVoided" character varying(255),
    "TrackingIdVoided" character varying(255),
    "TrackingIdBankco" character varying(255)
);
--
ALTER TABLE public."BankcoWalletPayment" OWNER TO postgres;
GRANT INSERT, UPDATE, DELETE ON public."BankcoWalletPayment" TO postgres;
--
CREATE INDEX "BankcoWalletPayment_key_idx" ON public."BankcoWalletPayment" USING HASH ("FirmwareMobile");
COMMENT ON INDEX public."BankcoWalletPayment_key_idx" IS 'Indice sobre la tabla BankcoWalletPayment que permite busquedas optmizadas por FirmwareMobile';
CREATE INDEX "BankcoWalletPayment_relship_idx" ON public."BankcoWalletPayment" USING HASH ("RelationShipId");
COMMENT ON INDEX public."BankcoWalletPayment_relship_idx" IS 'Indice sobre la tabla BankcoWalletPayment que permite busquedas optmizadas por RelationShipId';
--
COMMENT ON TABLE public."BankcoWalletPayment" IS 'Tabla de transacciones de pago';
COMMENT ON COLUMN public."BankcoWalletPayment"."IdWalletPayment" IS 'Id Autogenerado';
COMMENT ON COLUMN public."BankcoWalletPayment"."FirmwareMobile" IS 'Número de firmware móvil';
COMMENT ON COLUMN public."BankcoWalletPayment"."CreateDate" IS 'Fecha de la transaccion';
COMMENT ON COLUMN public."BankcoWalletPayment"."CancelDate" IS 'Fecha de cancelacion de la transaccion';
COMMENT ON COLUMN public."BankcoWalletPayment"."VoidedTransaction" IS 'Estado de la transaccion';
COMMENT ON COLUMN public."BankcoWalletPayment"."RelationShipId" IS 'Identificador de la billetera';
COMMENT ON COLUMN public."BankcoWalletPayment"."AccountTypeDestination" IS 'Tipo de cuenta destino';
COMMENT ON COLUMN public."BankcoWalletPayment"."AccountNumberDestination" IS 'Numero de Cuenta destino';
COMMENT ON COLUMN public."BankcoWalletPayment"."Amount" IS 'Monto de la transaccion';
COMMENT ON COLUMN public."BankcoWalletPayment"."TrackingId" IS 'Identificador de rastreo de la transaccion construido por MaasPay';
COMMENT ON COLUMN public."BankcoWalletPayment"."DescriptionTransaction" IS 'Descripcion de la transaccion';
COMMENT ON COLUMN public."BankcoWalletPayment"."MessageId" IS 'Identificador de rastreo de la transaccion construido por Bancolombia';
COMMENT ON COLUMN public."BankcoWalletPayment"."MessageIdVoided" IS 'Identificador de rastreo de la transaccion cancelada construido por Bancolombia';
COMMENT ON COLUMN public."BankcoWalletPayment"."TrackingIdVoided" IS 'Identificador de rastreo de la transaccion cancelada construido por MaasPay';
COMMENT ON COLUMN public."BankcoWalletPayment"."TrackingIdBankco" IS 'Identificador de rastreo de la transaccion construido por MaasPay para Bancolombia';


CREATE TABLE public."BankcoCashIn" (
    "IdCashIn" serial PRIMARY KEY  UNIQUE,
    "FullName" character varying(248),
    "RelationShipId" character varying(100),
    "FirmwareMobile" character varying(128),
    "PhoneNumber" character varying(25),
    "Email" character varying(100) NOT NULL, 
    "ConfirmId" character varying(2048) NOT null,
    "CreateDate" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "PaymentType" character varying(24),
    "PaymentUser" character varying(10),
    "PaymentInstitutionCode" character varying(10),
    "PaymentDescription" character varying(100),
    "Amount" double precision NOT NULL ,
    "IdentifierRecordPrepared"character varying(100),
    "StatusTransaction"  boolean NOT null,
    "StatusDescription" character varying(50),
    "DateTimeRecord" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP
);

COMMENT ON TABLE public."BankcoCashIn" IS 'Tabla de transacciones de CashIn';
COMMENT ON COLUMN public."BankcoCashIn"."IdCashIn" IS 'Id Autogenerado';
COMMENT ON COLUMN public."BankcoCashIn"."FullName" IS 'Nombre completo del usuario';
COMMENT ON COLUMN public."BankcoCashIn"."RelationShipId" IS 'Identificador de la billetera';
COMMENT ON COLUMN public."BankcoCashIn"."FirmwareMobile" IS 'Número de firmware móvil';
COMMENT ON COLUMN public."BankcoCashIn"."PhoneNumber" IS 'Telefono del usuario';
COMMENT ON COLUMN public."BankcoCashIn"."Email" IS 'Correo electronico del usuario';
COMMENT ON COLUMN public."BankcoCashIn"."ConfirmId" IS 'Codigo de confirmacion de la transaccion';
COMMENT ON COLUMN public."BankcoCashIn"."CreateDate" IS 'Fecha de la transaccion';
COMMENT ON COLUMN public."BankcoCashIn"."PaymentType" IS 'Tipo de pago';
COMMENT ON COLUMN public."BankcoCashIn"."PaymentUser" IS 'Tipo de usuario';
COMMENT ON COLUMN public."BankcoCashIn"."PaymentInstitutionCode" IS 'Codigo de la institucion bancaria';
COMMENT ON COLUMN public."BankcoCashIn"."PaymentDescription" IS 'Descripcion de la transaccion';
COMMENT ON COLUMN public."BankcoCashIn"."Amount" IS 'Monto de la transaccion';
COMMENT ON COLUMN public."BankcoCashIn"."IdentifierRecordPrepared" IS 'Identificador de rastreo de la transaccion';
COMMENT ON COLUMN public."BankcoCashIn"."StatusTransaction" IS 'Estado de la transaccion';
COMMENT ON COLUMN public."BankcoCashIn"."StatusDescription" IS 'Descripcion del estado de la transaccion';
COMMENT ON COLUMN public."BankcoCashIn"."DateTimeRecord" IS 'Fecha de la transaccion retornado por bancolombia';



select * from "ContractType"  
SELECT * FROM "ContractUser"

--TIPOS DE CONTRATOS DE AUTORIZACION

CREATE TABLE public."ContractType" (
    "IdContractType" serial PRIMARY KEY NOT NULL,
    "Description" character varying(250) NOT NULL,
    "Operator" character varying(250) NOT NULL,
    "Version" character varying(5) NOT NULL,
    "CreateDate" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "Enabled" boolean NOT NULL
);

COMMENT ON TABLE public."ContractType" IS 'Tabla de tipos de contratos de autorizacion';
COMMENT ON COLUMN public."ContractType"."IdContractType" IS 'Id Autogenerado';
COMMENT ON COLUMN public."ContractType"."Description" IS 'Descripcion del documento contrato';
COMMENT ON COLUMN public."ContractType"."Operator" IS 'Tercero asociado al contrato';
COMMENT ON COLUMN public."ContractType"."Version" IS 'Version del documento de contrato';
COMMENT ON COLUMN public."ContractType"."CreateDate" IS 'Fecha de creacion del registro';
COMMENT ON COLUMN public."ContractType"."Enabled" IS 'Registro activo o inactivo';
----

--CONTRATOS DE AUTORIZACION

CREATE TABLE public."ContractUser" (
    "IdContractUser" serial PRIMARY KEY NOT NULL,
    "IdUserMaasApp" INT NOT NULL,
    "IdContractType" INT NOT NULL,
    "CreateDate" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "Enabled" boolean NOT NULL
);

COMMENT ON TABLE public."ContractUser" IS 'Tabla de historicos de contratos de autorizacion por usuarios';
COMMENT ON COLUMN public."ContractUser"."IdContractUser" IS 'Id Autogenerado';
COMMENT ON COLUMN public."ContractUser"."IdUserMaasApp" IS 'Id del usuario, clave foranea con la tabla UserMaasApp';
COMMENT ON COLUMN public."ContractUser"."IdContractType" IS 'Id del tipo de contrato, clave foranea con la tabla ContractType';
COMMENT ON COLUMN public."ContractUser"."CreateDate" IS 'Fecha de creacion del registro';
COMMENT ON COLUMN public."ContractUser"."Enabled" IS 'Registro activo o inactivo';


drop view if exists  UserMaasWithUserBankco

CREATE VIEW UserMaasWithUserBankco AS
SELECT
um."PK_UserId",
um."PhoneNumber",
um."FirstName",
um."SecondName",
um."FirstLastName",
um."SecondLastName",
um."Email",
um."FirmwareMobile",
um."AuthenticateDate",
um."CreateDate",
um."IsEnable",
um."IsAuthenticate",
um."IdentificationTypeId",
um."Identification",
um."DateExpedition",
um."ExpeditionPlaceId",
um."OperationId",
um."SesionId",
um."TypeOtp",
um."OtpAuthenticationDate",
um."PinId",
um."LinkedWallet",
um."NumberWalletDiferentInformation",
um."TutorialViewed",
um."Provider",
um."IdAdvertising",
um."TermsConditionsId",
um."DateTermsConditions",
um."QuerysTullave",
um."QuerysCityMapper",
um."OTPsGenerated",
um."DateOTPsGenerated",
um."Recharges",
bw."Name",
bw."SurName",
bw."DocumentType",
bw."DocumentNumber",
bw."BirthDate",
bw."ProductTermsVersion",
bw."EnrollmentKey",
bw."Key",
bw."RelationShipId",
bw."Syncronization",
bw."CreateDate" as CreateDateBankco,
bw."UserEnabled",
bw."PinPassword",
bw."IdUserWallet"
FROM
    "UserMaasApp" um
INNER JOIN
    "BankcoUserWallet" bw ON um."FirmwareMobile" = bw."FirmwareMobile"
WHERE um."LinkedWallet" = true AND bw."UserEnabled" = true;


-- [13/12/2023 11:48:57 a. m.]
-- CREATE TRIGGER FOR FIRMWARE MOBILE UPDATING
-- cperez@maasapp.co
-- STATEMENT USED:
CREATE OR REPLACE FUNCTION update_firmware_wallet_fun()
  RETURNS TRIGGER
  LANGUAGE PLPGSQL
  AS
$$
BEGIN
    IF NEW."FirmwareMobile" IS NOT NULL THEN
     -- Se actualiza: BankcoUserWallet
         UPDATE public."BankcoUserWallet" SET "FirmwareMobile" = NEW."FirmwareMobile"
     WHERE "FirmwareMobile" = OLD."FirmwareMobile";
     -- Se actualiza: BankcoWalletPayment
         UPDATE public."BankcoWalletPayment" SET "FirmwareMobile" = NEW."FirmwareMobile"
     WHERE "FirmwareMobile" = OLD."FirmwareMobile";
    END IF;

    RETURN NEW;
END;
$$


CREATE OR REPLACE TRIGGER update_firmware_wallet_tgr
    BEFORE UPDATE OF "FirmwareMobile" ON public."UserMaasApp"
    FOR EACH ROW
    WHEN (OLD."FirmwareMobile" IS DISTINCT FROM NEW."FirmwareMobile")
    EXECUTE FUNCTION update_firmware_wallet_fun();
   
   
   -- STATEMENT USED:
GRANT EXECUTE ON FUNCTION public.update_firmware_wallet_fun() TO postgres;

-- STATEMENT USED:
GRANT TRIGGER ON public."UserMaasApp" TO postgres;
--
CREATE OR REPLACE FUNCTION update_user_enabled_fun()
  RETURNS TRIGGER 
  LANGUAGE PLPGSQL
  AS
$$
BEGIN
	IF NEW."FirmwareMobile" IS NULL AND NEW."TermsConditionsId" IS NULL AND NEW."IsEnable" = false THEN
     -- Se actualiza: BankcoUserWallet
		 UPDATE public."BankcoUserWallet" SET "UserEnabled" = false
     WHERE "FirmwareMobile" = OLD."FirmwareMobile";
     -- Se actualiza: OtpConfirmations
		 UPDATE public."OtpConfirmations" SET "Enable" = false
     WHERE "FirmwareMobile" = OLD."FirmwareMobile";     
	END IF;

	RETURN NEW;
END;
$$
-- STATEMENT USED:
CREATE OR REPLACE TRIGGER update_user_enabled_tgr
    BEFORE UPDATE OF "IsEnable" ON public."UserMaasApp"
    FOR EACH ROW
    WHEN (OLD."IsEnable" IS DISTINCT FROM NEW."IsEnable")
    EXECUTE FUNCTION update_user_enabled_fun();
-- STATEMENT USED:
GRANT EXECUTE ON function public.update_user_enabled_fun() TO postgres;
--
-- INICIO EventCounter
-- [31/07/2024 11:16:55 a. m.]
-- cperez@maasapp.co
-- En caso de depurar:
DROP TABLE IF EXISTS public."EventCounter";
--
-- DDL de creación tabla nueva:
CREATE TABLE "EventCounter"
(
    "Id" serial PRIMARY KEY,
    "CognitoUserId" uuid NOT NULL,
    "EventName" character varying(32) NOT NULL,
    "Counter" int DEFAULT 0 NOT NULL,
    "LastUpdateDate" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT "EventCounter_CognitoUserId_EventName_key" UNIQUE ("CognitoUserId", "EventName"),
    CONSTRAINT "EventCounter_PK" PRIMARY KEY ("Id")
);
--
COMMENT ON TABLE public."EventCounter"
    IS 'Tabla utilizada para llevar conteo por usuario de la operacion de Recarga de cara a activar una calificacion de la app, luego de un limite.';

COMMENT ON COLUMN public."EventCounter"."Id"
    IS 'Identificador unico PK de la tabla, autoincrementable.';

COMMENT ON COLUMN public."EventCounter"."CognitoUserId"
    IS 'Identificador del usuario Cognito registrado en AWS';

COMMENT ON COLUMN public."EventCounter"."EventName"
    IS 'Codigo que identifica el tipo de operacion realizada para el conteo: recarga';

COMMENT ON COLUMN public."EventCounter"."Counter"
    IS 'Contador entero del numero de eventos realizados';

COMMENT ON COLUMN public."EventCounter"."LastUpdateDate"
    IS 'Fecha de actualizacion para el cambio mas reciente en el contador';
--
ALTER TABLE public."EventCounter" OWNER TO postgres;
GRANT INSERT, UPDATE, DELETE ON public."EventCounter" TO postgres;
--
ALTER TABLE public."EventCounter" OWNER TO postgres;
GRANT INSERT, UPDATE, DELETE ON public."EventCounter" TO postgres;

-- Cambios extras en BBDD PRDN al existir la tabla:
ALTER TABLE IF EXISTS public."EventCounter" DROP CONSTRAINT IF EXISTS "EventCounter_IdUserWallet_EventName_key";
ALTER TABLE IF EXISTS public."EventCounter" DROP CONSTRAINT IF EXISTS "EventCounter_IdUserWallet_fkey";
--
ALTER TABLE public."EventCounter" DROP COLUMN "IdUserWallet";
ALTER TABLE public."EventCounter" ADD COLUMN "CognitoUserId" uuid NULL;
--
ALTER TABLE IF EXISTS public."EventCounter"
    ADD CONSTRAINT "EventCounter_CognitoUserId_EventName_key" UNIQUE ("CognitoUserId", "EventName");
-- FIN EventCounter
--
ALTER TABLE public."BankcoUserWallet" ADD "CognitoUserId" uuid NULL;

ALTER TABLE public."UserMaasApp" ADD "CognitoUserId" uuid NULL;

ALTER TABLE public."BankcoUserWallet" ADD "FailedLoginCounter" smallint DEFAULT 0 NOT NULL;

ALTER TABLE public."BankcoUserWallet" ADD "UserLockEndDate" timestamptz NULL;


CREATE TABLE public."ContractType" (
    "IdContractType" serial PRIMARY KEY NOT NULL,
    "Description" character varying(250) NOT NULL,
    "Operator" character varying(250) NOT NULL,
    "Version" character varying(5) NOT NULL,
    "CreateDate" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "Enabled" boolean NOT null,
    "UrlContractType" character varying(500),
    "Type" character varying(10) NOT null,
    "Order" int not null

);

COMMENT ON TABLE public."ContractType" IS 'Tabla de tipos de contratos de autorizacion';
COMMENT ON COLUMN public."ContractType"."IdContractType" IS 'Id Autogenerado';
COMMENT ON COLUMN public."ContractType"."Description" IS 'Descripcion del documento contrato';
COMMENT ON COLUMN public."ContractType"."Operator" IS 'Tercero asociado al contrato';
COMMENT ON COLUMN public."ContractType"."Version" IS 'Version del documento de contrato';
COMMENT ON COLUMN public."ContractType"."CreateDate" IS 'Fecha de creacion del registro';
COMMENT ON COLUMN public."ContractType"."Enabled" IS 'Registro activo o inactivo';
COMMENT ON COLUMN public."ContractType"."UrlContractType" IS 'Url del contrato';
COMMENT ON COLUMN public."ContractType"."Type" IS 'Categoria del contrato';
COMMENT ON COLUMN public."ContractType"."Order" IS 'Ordenacion del contrato';

----

ALTER TABLE public."ContractType" ADD "UrlContractType" character varying(500);
--ADD COLUMN "UrlContractType" character varying(500);

--CONTRATOS DE AUTORIZACION

CREATE TABLE public."ContractUser" (
    "IdContractUser" serial PRIMARY KEY NOT NULL,
    "IdUserMaasApp" INT NOT NULL,
    "CognitoUserId" character varying(100) NOT NULL,
    "IdContractType" INT NOT NULL,
    "CreateDate" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "Enabled" boolean NOT NULL
);

COMMENT ON TABLE public."ContractUser" IS 'Tabla de historicos de contratos de autorizacion por usuarios';
COMMENT ON COLUMN public."ContractUser"."IdContractUser" IS 'Id Autogenerado';
COMMENT ON COLUMN public."ContractUser"."IdUserMaasApp" IS 'Id del usuario, clave foranea con la tabla UserMaasApp';
COMMENT ON TABLE public."ContractUser" IS 'Tabla de historicos de contratos de autorizacion por usuarios';
COMMENT ON COLUMN public."ContractUser"."CognitoUserId" IS 'Id generado por cognito';
COMMENT ON COLUMN public."ContractUser"."IdContractType" IS 'Id del tipo de contrato, clave foranea con la tabla ContractType';
COMMENT ON COLUMN public."ContractUser"."CreateDate" IS 'Fecha de creacion del registro';
COMMENT ON COLUMN public."ContractUser"."Enabled" IS 'Registro activo o inactivo';


select from "ContractUser" cu 

CREATE TABLE public."CronJobsMaasApp" (
    "IdCronJobsMaasApp" serial PRIMARY KEY NOT NULL,
    "NameCronJob" character varying(50) NOT NULL,
    "CreateDate" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "ErrorCronJob" character varying(500)NULL,
);

COMMENT ON TABLE public."CronJobsMaasApp" IS 'Tabla de seguimiento para tareas programadas';
COMMENT ON COLUMN public."CronJobsMaasApp"."IdCronJobsMaasApp" IS 'Id Autogenerado';
COMMENT ON COLUMN public."CronJobsMaasApp"."NameCronJob" IS 'Nombre de la tarea programada';
COMMENT ON COLUMN public."CronJobsMaasApp"."CreateDate" IS 'Fecha de creacion del registro';
COMMENT ON COLUMN public."CronJobsMaasApp"."ErrorCronJob" IS 'Error generado al ejecutar la tarea programada';

ALTER TABLE public."BankcoUserWallet" ADD "IssuedDate" date NULL;

ALTER TABLE public."BankcoUserWallet"
ADD COLUMN "EmailNoPrivate" character varying(100) NULL;
COMMENT ON COLUMN public."BankcoUserWallet"."EmailNoPrivate" IS 'Dirección de correo electronico no privada (no Apple)';

COMMENT ON COLUMN public."BankcoUserWallet"."CognitoUserId" IS 'Id del usuario de cognito (uuid sub del tokenId de cognito)';
COMMENT ON COLUMN public."UserMaasApp"."CognitoUserId" IS 'Id del usuario de cognito (uuid sub del tokenId de cognito)';
COMMENT ON COLUMN public."BankcoUserWallet"."FailedLoginCounter" IS 'Contador de inicios de sesion fallidos';
COMMENT ON COLUMN public."BankcoUserWallet"."UserLockEndDate" IS 'Fecha fin de bloqueo de usuario';
COMMENT ON COLUMN public."BankcoUserWallet"."IssuedDate" IS 'Fecha de expedición del documento';


---
CREATE TABLE  public."PublicKeysMaasApp" (
    "pk_id" SERIAL PRIMARY KEY,
    "Firmware"  CHARACTER VARYING(256) NOT NULL,
    "PublicKey" CHARACTER VARYING(4096) NOT NULL,
    "CreatedDate" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
---
COMMENT ON TABLE public."PublicKeysMaasApp" IS 'Tabla maestro para claves publicas por cada usuario';
COMMENT ON COLUMN public."PublicKeysMaasApp"."Firmware" IS 'Identificador del dispositivo mobil del usuario';
COMMENT ON COLUMN public."PublicKeysMaasApp"."PublicKey" IS 'Clave publica para cifrado de datos';
COMMENT ON COLUMN public."PublicKeysMaasApp"."CreatedDate" IS 'Fecha de creacion del registro';
---
ALTER TABLE public."PublicKeysMaasApp" OWNER TO postgres;
GRANT INSERT, UPDATE, DELETE ON public."PublicKeysMaasApp" TO postgres;
---
CREATE INDEX PublicKeysMaasApp_firmware_idx ON public."PublicKeysMaasApp" USING HASH ("Firmware");
---

CREATE TABLE  public."PrivateKeysMaasApp" (
    "Prk_id" SERIAL PRIMARY KEY,
    "PrivateKey" CHARACTER VARYING(4096) NOT NULL,
    "CreatedDate" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

COMMENT ON TABLE public."PrivateKeysMaasApp" IS 'Tabla maestro para claves privadas por cada usuario';
COMMENT ON COLUMN public."PrivateKeysMaasApp"."PrivateKey" IS 'Clave privada para cifrado de datos';
COMMENT ON COLUMN public."PrivateKeysMaasApp"."CreatedDate" IS 'Fecha de creacion del registro';

select * from "BankcoPaySessionToken" bpst 


ALTER TABLE public."LinkCardDaily"
ADD COLUMN "CognitoUserId" character varying(100);
COMMENT ON COLUMN public."LinkCardDaily"."CognitoUserId" IS 'Identificador Cognito';
---
--- [17.SEP.2024 - cperez@maasapp.co] Ajuste en columna BankcoUserWallet.KEY para cambio en sessionToken de BancoPay:
ALTER TABLE public."BankcoUserWallet" ALTER COLUMN "Key" TYPE character varying(2000);
---
