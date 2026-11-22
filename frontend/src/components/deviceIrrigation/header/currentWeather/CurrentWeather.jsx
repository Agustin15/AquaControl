import styles from "./CurrentWeather.module.css";
import iconTemperature from "../../../../assets/img/temperatureWeather.png";
import iconHumidity from "../../../../assets/img/humidityIndicator.png";
import iconNoWeather from "../../../../assets/img/noWeather.png";
import { useMqtt } from "../../../../contexts/MqttContext";
import { useEffect } from "react";

export const CurrentWeather = () => {
  const { liveWeather } = useMqtt();
  let weatherIsCurrent = false;

  useEffect(() => {
    if (!liveWeather) return;
    
    let differenceInMillis =
      new Date().getTime() - new Date(liveWeather.localtime).getTime();

    if (differenceInMillis > 60 * 60 * 1000) weatherIsCurrent = false;
    else weatherIsCurrent = true;
  }, [liveWeather]);

  return (
    <ul className={styles.currentWeather}>
      <li>
        <img
          className={
            liveWeather != null || weatherIsCurrent
              ? styles.iconWeather
              : styles.iconNoWeather
          }
          src={liveWeather ? `https:${liveWeather.icon}` : iconNoWeather}
        ></img>

        {liveWeather || weatherIsCurrent ? (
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
