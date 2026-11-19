import styles from "./Plantations.module.css";
import iconNoPlantations from "../../../../assets/img/noPlantations.png";
import iconAdd from "../../../../assets/img/add.png";
import { usePlantation } from "../../../../contexts/plantationContext/PlantationContext";
import { useEffect } from "react";
import { Options } from "./options/Options";
import { List } from "./list/List";

export const Plantations = () => {
  const {
    plantations,
    loadingPlantations,
    errorPlantations,
    getPlantations,
    loadCropsTypes,
    setShowFormAdd,
  } = usePlantation();

  useEffect(() => {
    getPlantations();
    loadCropsTypes();
  }, []);

  return (
    <div className={styles.containPlantations}>
      {loadingPlantations && (
        <div className={styles.loadingFilter}>
          <span className={styles.loader}></span>
          <p>Cargando plantaciones...</p>
        </div>
      )}

      {!loadingPlantations && plantations.length == 0 && (
        <div className={styles.addPlantation}>
          <button onClick={() => setShowFormAdd(true)}>
            Nueva plantacion
            <img src={iconAdd}></img>
          </button>
        </div>
      )}

      {!loadingPlantations && errorPlantations && (
        <div className={styles.noPlantations}>
          <img src={iconNoPlantations}></img>
          <p>{errorPlantations}</p>
        </div>
      )}

      <List />
      <Options />
    </div>
  );
};
