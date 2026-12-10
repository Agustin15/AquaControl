import { PushNotifications } from "@capacitor/push-notifications";
import { Device } from "@capacitor/device";
import { getAuthTokenSaved } from "../securityStorage.js";
import { useAuth } from "./AuthContext.jsx";
import { useAlert } from "./AlertContext.jsx";
import { createContext, useContext, useState } from "react";
import { alertError } from "../components/alertSwal/alertSwal.js";

const localhostBackend = import.meta.env.VITE_BACKEND_LOCALHOST;

const UserDevicesTokensContext = createContext();

export const UserDevicesTokensProvider = ({ children }) => {
  const [notificationReceived, setNotificationReceived] = useState(null);
  const { updateAccessToken, userAuth } = useAuth();
  const { updateAlertStateToSeen } = useAlert();

  const registerNotifications = async () => {
    let permStatus = await PushNotifications.checkPermissions();

    if (permStatus.receive != "granted") return;

    const permision = await PushNotifications.requestPermissions();

    if (permision.receive == "granted") {
      await PushNotifications.register();

      PushNotifications.addListener("registration", async (token) => {
        const idMobileDevice = await Device.getId();

        try {
          await verifyIfExistsUserDeviceToken(
            idMobileDevice.identifier,
            token.value,
            true,
          );
        } catch (error) {
          console.log("No se pudieron activar las notificaciones push");
          return;
        }
      });

      getNotificationReceived();
    }
  };

  const getNotificationReceived = () => {
    PushNotifications.addListener(
      "pushNotificationReceived",
      (notification) => {
        setNotificationReceived(notification);
        updateAlertStateToSeen(notification.data.idAlert, false);
      },
    );
  };

  const verifyIfExistsUserDeviceToken = async (
    idMobileDevice,
    token,
    retry,
  ) => {
    try {
      const accessToken = await getAuthTokenSaved("accessToken");

      const response = await fetch(localhostBackend + "/api/userDeviceToken", {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${accessToken}`,
        },
        body: JSON.stringify({
          id: idMobileDevice,
          idUser: userAuth.id,
          token: token,
        }),
      });

      const result = await response.json();

      if (!response.ok) {
        if (response.status === 401 && retry) {
          await updateAccessToken();
          await verifyIfExistsUserDeviceToken(idMobileDevice, token, false);
        }
        throw new Error(result.message);
      }
    } catch (error) {
      const errorMessage =
        error?.message ||
        "Error al actualizar o agregar el token del dispositivo móvil";
      throw new Error(errorMessage);
    }
  };

  return (
    <UserDevicesTokensContext.Provider
      value={{
        notificationReceived,
        setNotificationReceived,
        registerNotifications,
      }}
    >
      {children}
    </UserDevicesTokensContext.Provider>
  );
};

export const useUserDevicesTokens = () => useContext(UserDevicesTokensContext);
