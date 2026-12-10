import styles from "./List.module.css";
import iconDelete from "../../../../../assets/img/delete.png";
import iconEdit from "../../../../../assets/img/edit.png";
import { useFormTank } from "../../../../../contexts/tankContext/FormTankContext";
import { useTank } from "../../../../../contexts/tankContext/TankContext";
import { useMqtt } from "../../../../../contexts/MqttContext";
import { DrawingLevelTank } from "../../../drawingLevelTank/DrawingLevelTank";
import { alertWarning } from "../../../../alertSwal/alertSwal";

export const List = ({ tanks }) => {
  const { setEditTank, setDeleteTank } = useTank();
  const { setValuesForm } = useFormTank();
  const { deviceConnection } = useMqtt();

  console.log(tanks);
  return (
    <ul className={styles.tanks}>
      {tanks.map((tank, index) => (
        <li key={index}>
          <DrawingLevelTank currentLevelTank={100} />
          <span>Tanque N°{tank.id}</span>

          <div className={styles.edit}>
            <span>Altura: {tank.height}cm</span>
          </div>

          <div className={styles.options}>
            <button
              onClick={() => { setDeleteTank(tank);
                // if (deviceConnection != "online")
                //   return alertWarning(
                //     "No se puede comunicar con un equipo de riego el cual no esta conectado al servidor",
                //   );
                // else
              }}
            >
              <img className={styles.iconDelete} src={iconDelete}></img>
            </button>
            <button
              onClick={() => {
                setValuesForm({ id: tank.id, height: tank.height });
                setEditTank(tank);
              }}
            >
              <img src={iconEdit}></img>
            </button>
          </div>
        </li>
      ))}
    </ul>
  );
};
