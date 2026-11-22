import styles from "./Realtime.module.css";
import { Monitoring } from "./monitoring/Monitoring";
import { SvgRepresentation } from "./svgReprentation/SvgRepresentation";

export const Realtime = () => {
  return (
    <div className={styles.realtime}>
      <SvgRepresentation />
      <Monitoring />
    </div>
  );
};
