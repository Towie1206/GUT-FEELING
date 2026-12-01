public interface IMinigame2DInteractable
{
    // Tên hoặc mô tả hành động hiển thị khi nhân vật 2D tiến lại gần (100% English, vd: "[E] Clean clothes", "[E] Slide mirror").
    string PromptText { get; }

    // Vật thể này hiện tại có cho phép tương tác hay không (ví dụ: đã làm xong task hoặc chưa tới lượt thì trả về false).
    bool CanInteract { get; }

    // Bật/tắt hiệu ứng highlight hoặc mũi tên chỉ điểm khi nhân vật 2D đi vào/ra vùng tương tác.
    void SetHighlight(bool isHighlighted);

    // Thực thi hành động khi nhân vật 2D bấm phím tương tác [E].
    void Interact2D(Minigame2DPlayer player2D);
}
