using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
using Newtonsoft.Json;
using UnityEngine;

public class LoadDataManager : MonoBehaviour
{
    public static FirebaseUser firebaseUser;
    public static User UserData;

    private DatabaseReference reference;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FirebaseApp app = FirebaseApp.DefaultInstance;
        reference = FirebaseDatabase.DefaultInstance.RootReference;

        firebaseUser = FirebaseAuth.DefaultInstance.CurrentUser;

        if (firebaseUser != null)
        {
            GetUserData();
        }
        else
        {
            Debug.LogError("Không có Firebase user đang đăng nhập.");
        }
    }

    public void GetUserData()
    {
        if (firebaseUser == null)
        {
            Debug.LogError("Không thể tải dữ liệu: FirebaseUser đang null.");
            return;
        }

        reference.Child("Users").Child(firebaseUser.UserId)
            .GetValueAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled || task.IsFaulted)
                {
                    Debug.LogError("Đọc dữ liệu thất bại: " + task.Exception);
                    return;
                }

                DataSnapshot snapshot = task.Result;

                if (snapshot.Exists && snapshot.Value != null)
                {
                    try
                    {
                        string json = snapshot.GetRawJsonValue();
                        UserData = JsonConvert.DeserializeObject<User>(json);

                        if (UserData == null)
                        {
                            Debug.LogError("Firebase có dữ liệu nhưng không tạo được User.");
                            return;
                        }

                        Debug.Log("Đọc dữ liệu user thành công: " + json);
                    }
                    catch (System.Exception exception)
                    {
                        Debug.LogError("Lỗi phân tích JSON user: " + exception);
                    }

                    return;
                }

                UserData = new User("", 100, 50, new Map());

                reference.Child("Users").Child(firebaseUser.UserId)
                    .SetRawJsonValueAsync(UserData.ToString())
                    .ContinueWithOnMainThread(writeTask =>
                    {
                        if (writeTask.IsCanceled || writeTask.IsFaulted)
                        {
                            Debug.LogError(
                                "Tạo dữ liệu user thất bại: " + writeTask.Exception);
                            return;
                        }

                        Debug.Log("Đã tạo dữ liệu user mặc định.");
                    });
            });
    }
}
