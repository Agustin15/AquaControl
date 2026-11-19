import styles from "./SettingsSensor.module.css";
import iconSettings from "../../../../../assets/img/config.png";
import iconSensor from "../../../../../assets/img/humiditySensor.png";
import { usePlantation } from "../../../../../contexts/plantationContext/PlantationContext";
import { useMqtt } from "../../../../../contexts/MqttContext";
import { useState } from "react";
import { alertWarning } from "../../../../alertSwal/alertSwal";

export const SettingsSensor = ({ plantation }) => {
  const { setSettingSensor } = usePlantation();
  const { sendCalibrationSensorPlantation, deviceStateConnection } = useMqtt();
  const [message, setMessage] = useState("");

  const handleCalibration = async (option) => {
    if (deviceStateConnection != "online")
      return alertWarning(
        "No se puede comunicar con un equipo de riego el cual no esta conectado al servidor",
      );

    const result = await sendCalibrationSensorPlantation(plantation.id, option);

    if (result) {
      if (option == "setWetSensor")
        setMessage("Calibracion del sensor en tierra húmeda realizada");
      else if (option == "setDrySensor")
        setMessage("Calibracion del sensor en tierra seca realizada");
    }
  };
  return (
    <div className={styles.settingsSensor}>
      <div className={styles.header}>
        <img src={iconSettings}></img>
        <h3>Calibrar sensor de humedad plantacion N° {plantation.id}</h3>
        <button onClick={() => setSettingSensor(false)}>Cerrar</button>
      </div>

      <div className={styles.content}>
        <div className={styles.calibration}>
          <h5>
            Calibracion del sensor <img src={iconSensor} />
          </h5>

          <div className={styles.buttons}>
            <button onClick={() => handleCalibration("setDrySensor")}>
              Calibrar tierra seca
            </button>
            <button onClick={() => handleCalibration("setWetSensor")}>
              Calibrar tierra húmeda
            </button>
          </div>
          <p>{message}</p>
        </div>

        <h5>Pasos para calibrar el sensor:</h5>
        <ul>
          <li>Conecte el sensor al equipo.</li>
          <li>
            Inserte el sensor en una muestra de tierra completamente seca.
          </li>
          <li>
            Presione el botón de calibración para tierra seca para que el equipo
            guarde la calibracion.
          </li>
          <li>
            Retire el sensor y colóquelo en la misma muestra de tierra
            previamente humedecida.
          </li>
          <li>
            Presione el botón de calibración para tierra húmeda para finalizar
            el proceso.
          </li>
        </ul>
      </div>
    </div>
  );
};
