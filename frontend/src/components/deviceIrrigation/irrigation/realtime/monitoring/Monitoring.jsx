import styles from "./Monitoring.module.css";
import iconInfo from "../../../../../assets/img/info.png";
import { useMqtt } from "../../../../../contexts/MqttContext.jsx";
import { useState } from "react";
import { DrawingLevelHumidity } from "../../../drawingLevelHumidity/DrawingLevelHumidity";
import { DrawingLevelTank } from "../../../drawingLevelTank/DrawingLevelTank";
import { DetailsPlantation } from "./detailsPlantation/DetailsPlantation.jsx";
import { createPortal } from "react-dom";
import { Modal } from "../../../../modal/Modal.jsx";
import { getCustomMessagePlantation, getCustomMessageTank } from "./function";

export const Monitoring = () => {
  const {
    currentHumidityPlantation,
    currentLevelTank,
    plantationLiveSelected,
  } = useMqtt();

  const [showInfoPlantation, setShowInfoPlantation] = useState(false);
  const { messageTank, colorMessageTank } =
    getCustomMessageTank(currentLevelTank);

  const { messageHumidity, colorMessageHumidity } = getCustomMessagePlantation(
    currentHumidityPlantation,
    plantationLiveSelected,
  );

  return (
    <ul className={styles.monitoring}>
      <li>
        <DrawingLevelTank currentLevelTank={currentLevelTank} />
        <div className={styles.column}>
          <span>Nivel de agua tanque:{currentLevelTank}%</span>
          <b style={{ color: colorMessageTank }}>{messageTank}</b>
        </div>
      </li>

      <li>
        <DrawingLevelHumidity
          humidity={currentHumidityPlantation}
          plantation={plantationLiveSelected}
        />
        <div className={styles.column}>
          <span>
            Rango humedad: {plantationLiveSelected.cropType.humidityMin}% -{" "}
            {plantationLiveSelected.cropType.humidityMax}%
          </span>
          <span>Humedad actual:{currentHumidityPlantation}%</span>
          <b style={{ color: colorMessageHumidity }}>{messageHumidity}</b>
        </div>
      </li>

      <li>
        <img src={iconInfo}></img>
        <div className={styles.column}>
          <span>
            Plantacion N°
            <b>{plantationLiveSelected.id}</b>
          </span>

          <b
            onClick={() => setShowInfoPlantation(true)}
            style={{ color: "#25b0d0" }}
          >
            Ver detalles del cultivo
          </b>
        </div>

        {showInfoPlantation &&
          createPortal(
            <Modal>
              <DetailsPlantation
                plantation={plantationLiveSelected}
                setShowInfoPlantation={setShowInfoPlantation}
              />
            </Modal>,
            document.getElementById("contentBody"),
          )}
      </li>
    </ul>
  );
};
