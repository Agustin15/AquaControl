import styles from "./Header.module.css";
import iconConnected from "../../../assets/img/connected.png";
import iconNotConnected from "../../../assets/img/noConnected.png";
import { createPortal } from "react-dom";
import { useState } from "react";
import { useNavigate } from "react-router";
import { useDevice } from "../../../contexts/deviceContext/DeviceContext";
import { useMqtt } from "../../../contexts/MqttContext";
import { StateMqttConnection } from "../stateMqttConnection/StateMqttConnection";
import { CurrentWeather } from "../currentWeather/CurrentWeather";
import { Modal } from "../../modal/Modal";
import { DeviceConnection } from "./deviceConnection/DeviceConnection";

export const Header = () => {
  const [showDeviceConnection, setShowDeviceConnection] = useState(false);
  const { deviceSelected } = useDevice();
  const { deviceStateConnection } = useMqtt();
  let navigate = useNavigate();

  return (
    <ul className={styles.header}>
      <li className={styles.back}>
        <button onClick={() => navigate("/devices")}>Volver</button>
      </li>

      <li className={styles.deviceConnection}>
        <button onClick={() => setShowDeviceConnection(true)}>
          <h3>{deviceSelected.placeName}</h3>
          <img
            className={styles.deviceConnection}
            src={
              deviceStateConnection == "online"
                ? iconConnected
                : iconNotConnected
            }
          />
        </button>
      </li>

      <li className={styles.info}>
        <CurrentWeather />
        <StateMqttConnection />
      </li>

      {showDeviceConnection &&
        createPortal(
          <Modal>
            <DeviceConnection
              deviceStateConnection={deviceStateConnection}
              setShowDeviceConnection={setShowDeviceConnection}
            ></DeviceConnection>
          </Modal>,
          document.getElementById("contentBody"),
        )}
    </ul>
  );
};
