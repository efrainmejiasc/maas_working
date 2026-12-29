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
-- [13/12/2023 11:48:57 a. m.]
-- CREATE TRIGGER FOR ENABLING USER
-- cperez@maasapp.co
CREATE OR REPLACE FUNCTION update_user_enabled_fun()
  RETURNS TRIGGER 
  LANGUAGE PLPGSQL
  AS
$$
BEGIN
	IF NEW."FirmwareMobile" IS NULL AND NEW."TermsConditionsId" IS NULL AND NEW."IsEnable" = false THEN
     -- Se actualiza: BankcoUserWallet
     -- Nota: Se deshabilito esta accion para no dejar la billetera del usuario no habilitada.
		 --UPDATE public."BankcoUserWallet" SET "UserEnabled" = false
     --WHERE "FirmwareMobile" = OLD."FirmwareMobile";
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
-- [16/04/2024 2:28:01 p. m.]
-- CREATE TRIGGER FOR COGNITOID UPDATING
-- cperez@maasapp.co
-- STATEMENT USED:
CREATE OR REPLACE FUNCTION update_cognitoid_wallet_fun()
  RETURNS TRIGGER
  LANGUAGE PLPGSQL
  AS
$$
BEGIN
    IF NEW."CognitoUserId" IS NOT NULL THEN
     -- Se actualiza: BankcoUserWallet
     UPDATE public."BankcoUserWallet" SET "CognitoUserId" = NEW."CognitoUserId"
     WHERE "CognitoUserId" = OLD."CognitoUserId";
    END IF;

    RETURN NEW;
END;
$$

-- [16/04/2024 2:28:01 p. m.]
-- CREATE TRIGGER FOR COGNITOID UPDATING
-- cperez@maasapp.co
-- STATEMENT USED:
CREATE OR REPLACE TRIGGER update_cognitoid_wallet_tgr
    BEFORE UPDATE OF "CognitoUserId" ON public."UserMaasApp"
    FOR EACH ROW
    WHEN (OLD."CognitoUserId" IS DISTINCT FROM NEW."CognitoUserId")
    EXECUTE FUNCTION update_cognitoid_wallet_fun();
   
-- STATEMENT USED:
GRANT EXECUTE ON FUNCTION public.update_cognitoid_wallet_fun() TO postgres;
--

