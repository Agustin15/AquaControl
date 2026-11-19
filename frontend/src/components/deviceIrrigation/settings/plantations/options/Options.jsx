import { createPortal } from "react-dom";
import { Modal } from "../../../../modal/Modal.jsx";
import { Add } from "../addPlantation/Add.jsx";
import { Edit } from "../editPlantation/Edit.jsx";
import { Info } from "../info/Info.jsx";
import { Delete } from "../deletePlantation/Delete.jsx";
import { SettingsSensor } from "../settingsSensor/SettingsSensor.jsx";
import { usePlantation } from "../../../../../contexts/plantationContext/PlantationContext.jsx";

export const Options = () => {
  const {
    showFormAdd,
    infoPlantation,
    editPlantation,
    deletePlantation,
    settingSensor,
  } = usePlantation();
  return (
    <>
      {showFormAdd &&
        createPortal(
          <Modal>
            <Add />
          </Modal>,
          document.getElementById("contentBody"),
        )}

      {infoPlantation &&
        createPortal(
          <Modal>
            <Info />
          </Modal>,
          document.getElementById("contentBody"),
        )}

      {editPlantation &&
        createPortal(
          <Modal>
            <Edit />
          </Modal>,
          document.getElementById("contentBody"),
        )}

      {deletePlantation &&
        createPortal(
          <Modal>
            <Delete />
          </Modal>,
          document.getElementById("contentBody"),
        )}

      {settingSensor &&
        createPortal(
          <Modal>
            <SettingsSensor plantation={settingSensor} />
          </Modal>,
          document.getElementById("contentBody"),
        )}
    </>
  );
};
