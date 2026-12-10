import styles from "./List.module.css";
import iconDelete from "../../../../../assets/img/delete.png";
import iconEdit from "../../../../../assets/img/edit.png";
import iconInfo from "../../../../../assets/img/info.png";
import iconReader from "../../../../../assets/img/comunUser.png";
import iconOperator from "../../../../../assets/img/admin.png";
import { useDevice } from "../../../../../contexts/deviceContext/DeviceContext";
import { useUserDevice } from "../../../../../contexts/UsersDeviceContext";
import { useAuth } from "../../../../../contexts/AuthContext";

export const List = () => {
  const { setInfoUser, setDeleteUser, setEditUser } = useUserDevice();
  const { deviceSelected } = useDevice();
  const { userAuth } = useAuth();

  console.log(deviceSelected.usersDevice);
  return (
    <ul className={styles.users}>
      {deviceSelected.usersDevice.map((userOfDevice) => (
        <li key={userOfDevice.user.id}>
          <div className={styles.userHeader}>
            <img
              className={styles.userAvatar}
              src={userOfDevice.role == "Operador" ? iconOperator : iconReader}
            />
            <div className={styles.mainInfo}>
              <b>{userOfDevice.user.username}</b>
              <b>{userOfDevice.role}</b>
            </div>
          </div>

          {userOfDevice.user.id != userAuth.id ? (
            <div className={styles.options}>
              <button onClick={() => setDeleteUser(userOfDevice)}>
                <img className={styles.iconDelete} src={iconDelete} />
              </button>
              <button onClick={() => setEditUser(userOfDevice)}>
                <img src={iconEdit} />
              </button>
              <button onClick={() => setInfoUser(userOfDevice)}>
                <img src={iconInfo} />
              </button>
            </div>
          ) : (
            <p>Tú</p>
          )}
        </li>
      ))}
    </ul>
  );
};
