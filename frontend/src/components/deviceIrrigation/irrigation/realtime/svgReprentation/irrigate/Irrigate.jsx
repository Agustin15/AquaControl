import styles from "./Irrigate.module.css";
import iconHumidityOptime from "../../../../../../assets/img/adviceHumidityOptime.png";
import iconNoWater from "../../../../../../assets/img/adviceNoWater.png";
import {
  alertConfirm,
  alertErrorIrrigation,
  alertWarning,
} from "../../../../../alertSwal/alertSwal.js";
import { useWaterPlantation } from "../../../../../../contexts/WaterPlantationContext.jsx";
import { useEffect } from "react";
import { LastWaterPlantation } from "./LastWaterPlantation.jsx";
import { useMqtt } from "../../../../../../contexts/MqttContext.jsx";

export const Irrigate = () => {
  const {
    deviceConnection,
    currentLevelTank,
    currentHumidityPlantation,
    liveWeather,
    plantationLiveSelected,
    sendStartWaterPlantation,
    sendStopWaterPlantation,
    waterPlantationLiveInProgress,
  } = useMqtt();

  const { fetchGetLastWaterPlantation, lastWaterPlantation } =
    useWaterPlantation();

  const handleStartIrrigation = async () => {
    if (deviceConnection != "online")
      return alertWarning(
        "No se puede comunicar con un equipo de riego el cual no esta conectado al servidor",
      );

    if (currentHumidityPlantation >= plantationLiveSelected.humidityMax)
      return alertErrorIrrigation(
        "La plantacion ya esta en su nivel optimo de humedad",
        iconHumidityOptime,
      );

    if (currentLevelTank <= 15)
      return alertErrorIrrigation(
        "El nivel de agua del tanque es insuficiente para el iniciar el riego",
        iconNoWater,
      );

    if (
      liveWeather &&
      liveWeather.precipitationChance >= 75 &&
      plantationLiveSelected.indoor == false
    ) {
      const result = await alertConfirm(
        "Hay alta probabilidad de lluvia y su plantacion no es techada.¿Desea realizar el riego?",
      );
      if (result.isConfirmed) sendStartWaterPlantation();
      else return;
    }
  };

  useEffect(() => {
    fetchGetLastWaterPlantation(false);
  }, []);

  return (
    <div className={styles.actionIrrigation}>
      <div className={styles.lastIrrigation}>
        Ultimo riego:
        {lastWaterPlantation ? (
          <LastWaterPlantation lastWaterPlantation={lastWaterPlantation} />
        ) : (
          <span>Sin riegos aun</span>
        )}
      </div>

      <button
        onClick={() => {
          waterPlantationLiveInProgress
            ? sendStopWaterPlantation()
            : handleStartIrrigation();
        }}
        className={
          waterPlantationLiveInProgress
            ? styles.irrigationInCurse
            : styles.irrigationStop
        }
      >
        {!waterPlantationLiveInProgress ? "Iniciar riego" : "Detener riego"}
      </button>
    </div>
  );
};
