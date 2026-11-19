import styles from "./DeviceConnection.module.css";
import iconConnected from "../../../../assets/img/connected.png";
import iconNotConnected from "../../../../assets/img/noConnected.png";

export const DeviceConnection = ({
  deviceStateConnection,
  setShowDeviceConnection,
}) => {
  return (
    <div className={styles.stateAdvice}>
      <img
        src={
          deviceStateConnection == "online" ? iconConnected : iconNotConnected
        }
      ></img>

      <h4>
        {deviceStateConnection == "online"
          ? "Equipo de riego conectado"
          : "El equipo de riego no pudo establecer conexion con el servidor"}
      </h4>
      
      {deviceStateConnection == "offline" && (
        <div className={styles.steps}>
          <span>Pasos a revisar:</span>
          <ul>
            <li>
              Revise que el router al que se conecta el equipo esté encendido y
              funcionando correctamente.
            </li>
            <li>Revise que el equipo este conectado a la red del router.</li>
            <li>Revise si el equipo esta conectado a una fuente de energia.</li>
            <li>
              Si ha realizado todo lo anterior y sigue sin establecerse la
              conexion, es problema es de nuestros servidores.
            </li>
          </ul>
        </div>
      )}
      <button onClick={() => setShowDeviceConnection(false)}>Volver</button>
    </div>
  );
};
