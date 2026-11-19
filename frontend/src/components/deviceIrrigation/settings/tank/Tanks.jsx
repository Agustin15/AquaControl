import styles from "./Tanks.module.css";
import iconAdd from "../../../../assets/img/add.png";
import iconNoTanks from "../../../../assets/img/noTanks.png";
import { useEffect } from "react";
import { useTank } from "../../../../contexts/tankContext/TankContext";
import { Options } from "./options/Options";
import { List } from "./list/List";

export const Tanks = () => {
  const { tanks, loadingTanks, errorTanks, getTanks, setShowFormAdd } =
    useTank();

  useEffect(() => {
    getTanks();
  }, []);

  return (
    <div className={styles.containTanks}>
      {loadingTanks && (
        <div className={styles.loadingFilter}>
          <span className={styles.loader}></span>
          <p>Cargando tanques...</p>
        </div>
      )}

      {!loadingTanks && tanks.length == 0 && (
        <div className={styles.addTank}>
          <button onClick={() => setShowFormAdd(true)}>
            Nuevo tanque
            <img src={iconAdd}></img>
          </button>
        </div>
      )}

      {!loadingTanks && errorTanks && (
        <div className={styles.noTanks}>
          <img src={iconNoTanks}></img>
          <p>{errorTanks}</p>
        </div>
      )}

      <List tanks={tanks} />

      <Options />
    </div>
  );
};
