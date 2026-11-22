using UnityEngine;

/// <summary>
/// Script làm cho đèn Tivi ở Main Menu chớp tắt lập lòe tự nhiên như TV cổ.
/// </summary>
public class MenuTVFlicker : MonoBehaviour
{
    [Header("1. BÓNG ĐÈN TIVI")]
    [Tooltip("Kéo cái đèn PointLight_TVGlow vào đây (nếu gắn script này vào chính cái đèn thì để trống nó tự nhận)")]
    [SerializeField] private Light denTivi;

    [Header("2. CÀI ĐẶT ĐỘ SÁNG VÀ CHỚP NHÁY")]
    [Tooltip("Độ sáng chuẩn bình thường của Tivi")]
    [SerializeField] private float doSangGoc = 24f;

    [Tooltip("Độ rung lắc thêm bớt (Ví dụ gốc 24, rung lắc 5 thì sáng trong khoảng 19 đến 29)")]
    [SerializeField] private float doRungLac = 5f;

    [Tooltip("Tốc độ chớp nháy (số càng to thì chớp càng nhanh)")]
    [SerializeField] private float tocDoChop = 15f;

    [Header("3. HIỆU ỨNG SỤT ĐIỆN (CHỚP TẮT KINH DỊ)")]
    [Tooltip("Tỉ lệ thỉnh thoảng bị sụt nguồn chớp tắt một cái (0.05 là 5%)")]
    [Range(0f, 1f)]
    [SerializeField] private float tiLeSutDien = 0.05f;

    [Tooltip("Khi sụt điện thì độ sáng tụt xuống còn bao nhiêu % (0.3 là còn 30%)")]
    [SerializeField] private float giamSangKhiSut = 0.3f;

    private void Start()
    {
        // Nếu em quên chưa kéo đèn vào ô Inspector thì code tự tìm bóng đèn trên GameObject này
        if (denTivi == null)
        {
            denTivi = GetComponent<Light>();
        }
    }

    private void Update()
    {
        // Nếu không tìm thấy đèn thì không làm gì cả để tránh báo lỗi đỏ
        if (denTivi == null) return;

        // BƯỚC 1: Dùng hàm PerlinNoise để tạo sóng chập chờn êm ái (kết quả trả về từ 0.0 đến 1.0)
        // Time.time là thời gian trôi qua từ lúc bật game
        float songChop = Mathf.PerlinNoise(Time.time * tocDoChop, 0f);

        // BƯỚC 2: Tính độ sáng mới dựa theo sóng rung
        // (songChop - 0.5f) sẽ ra số từ -0.5 đến +0.5
        // Nhân với 2 và doRungLac để độ sáng lượn lên lượn xuống quanh mốc doSangGoc
        float doSangMoi = doSangGoc + (songChop - 0.5f) * 2f * doRungLac;

        // BƯỚC 3: Thỉnh thoảng cho dòng điện bị sụt một phát ngẫu nhiên
        if (Random.value < tiLeSutDien)
        {
            doSangMoi *= giamSangKhiSut;
        }

        // BƯỚC 4: Gán độ sáng vừa tính vào bóng đèn
        denTivi.intensity = doSangMoi;
    }
}
