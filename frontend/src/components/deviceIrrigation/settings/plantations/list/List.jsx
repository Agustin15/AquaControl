import styles from "./List.module.css";
import iconSettings from "../../../../../assets/img/config.png";
import iconDelete from "../../../../../assets/img/delete.png";
import iconInfo from "../../../../../assets/img/info.png";
import iconEdit from "../../../../../assets/img/edit.png";
import { usePlantation } from "../../../../../contexts/plantationContext/PlantationContext";
import { useFormPlantation } from "../../../../../contexts/plantationContext/FormPlantationContext";
import { useMqtt } from "../../../../../contexts/MqttContext";
import { alertWarning } from "../../../../alertSwal/alertSwal";

export const List = () => {
  const {
    plantations,
    setInfoPlantation,
    setEditPlantation,
    setDeletePlantation,
    setSettingSensor,
  } = usePlantation();
  const { setValuesForm } = useFormPlantation();
  const { deviceStateConnection } = useMqtt();

  return (
    <ul className={styles.plantations}>
      {plantations.map((plantation, index) => (
        <li key={index}>
          <button
            className={styles.settings}
            onClick={() => setSettingSensor(plantation)}
          >
            <img src={iconSettings}></img>
          </button>
          <img
            className={styles.iconPlantation}
            src={plantation.cropType.image}
          ></img>

          <div className={styles.details}>
            <span>Plantacion N°{plantation.id}</span>
            <span>Cultivo:{plantation.cropType.name}s</span>
            <div className={styles.options}>
              <button
                onClick={() => {
                  if (deviceStateConnection != "online")
                    return alertWarning(
                      "No se puede comunicar con un equipo de riego el cual no esta conectado al servidor",
                    );
                  else setDeletePlantation(plantation);
                }}
              >
                <img className={styles.iconDelete} src={iconDelete}></img>
              </button>
              <button
                onClick={() => {
                  setValuesForm(plantation);
                  setEditPlantation(plantation);
                }}
              >
                <img src={iconEdit}></img>
              </button>
              <button onClick={() => setInfoPlantation(plantation)}>
                <img src={iconInfo}></img>
              </button>
            </div>
          </div>
        </li>
      ))}
    </ul>
  );
};
