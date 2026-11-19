import styles from "./CurrentWeather.module.css";
import iconTemperature from "../../../assets/img/temperatureWeather.png";
import iconHumidity from "../../../assets/img/humidityIndicator.png";
import iconNoWeather from "../../../assets/img/noWeather.png";
import { useMqtt } from "../../../contexts/MqttContext";

export const CurrentWeather = () => {
  const { liveWeather } = useMqtt();

  return (
    <ul className={styles.currentWeather}>
      <li>
        <img
          className={
            liveWeather != null ? styles.iconWeather : styles.iconNoWeather
          }
          src={liveWeather ? `https:${liveWeather.icon}` : iconNoWeather}
        ></img>

        {liveWeather ? (
          <div className={styles.row}>
            <div>
              <img src={iconTemperature}></img>
              <span>{liveWeather.temperature}°</span>
            </div>

            <div>
              <img src={iconHumidity}></img>
              <span>{liveWeather.humidity}%</span>
            </div>
          </div>
        ) : (
          <span>Sin datos del clima</span>
        )}
      </li>
    </ul>
  );
};
