using System;
using System.Collections.Generic;
using System.Security;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ListScore : MonoBehaviour
{
    public Button Add;
    public Button Edit;
    public Button Remove;
    public InputField Name;
    public InputField Score;
    public TextMeshProUGUI List;
    public Text Notice;
    private Dictionary<string, int> scores = new Dictionary<string, int>();

    private void Start()
    {
        UpdateListText();
    }

    public void ClickAddButton()
    {
        clearNotice();
        var m_Name = Name.text;
        var m_Score = Score.text;
        // 1. Kiểm tra xem Name và Score đã được điền đúng chưa ! 
        if (!string.IsNullOrWhiteSpace(m_Name) && int.TryParse(m_Score, out int true_Score))
        {
            // Nếu hợp lệ thì tiến hành xử lý kiểm tra xem key tồn tại chưa , nếu chưa thì add , nếu rồi thì báo yêu cầu ấn edit
            if (scores.ContainsKey(m_Name))
            {
                // Trường hợp đã tồn tại
                setNotice(Color.red, m_Name +" đã tồn tại vui lòng ấn edit để chỉnh sửa !");
            }
            else
            {
                // Trường hợp chưa tồn tại thì thêm
                scores.Add(m_Name, true_Score);
                setNotice(Color.green, "Đã thêm danh sách thành công !");
                UpdateListText();
            }           
        }
        else
        {
            setNotice(Color.red, "Chưa điền đúng Name và Score");
        }
    }

    public void ClickEditButton() {
        clearNotice();
        var m_Name = Name.text;
        var m_Score = Score.text;
        // 1. Kiểm tra xem Name và Score đã được điền đúng chưa ! 
        if (!string.IsNullOrWhiteSpace(m_Name) && int.TryParse(m_Score, out int true_Score))
        {
            // Nếu hợp lệ thì tiến hành xử lý kiểm tra xem key tồn tại chưa , nếu chưa thì add , nếu rồi thì báo yêu cầu ấn edit
            if (scores.ContainsKey(m_Name))
            {
                // Trường hợp đã tồn tại
                scores[m_Name] = true_Score;
                setNotice(Color.green, "Đã chỉnh sửa "+ m_Name +" thành công!");
                UpdateListText();
            }
            else
            {
                setNotice(Color.red, "Không tìm thấy "+ m_Name +" vui lòng ấn 'Add' để thêm !");
            }
            // Sau khi kiểm tra xử lý xong hết thì Update lại hiển thị
        }
        else
        {
            setNotice(Color.red, "Chưa điền đúng Name và Score");
        }
    }

    public void ClickRemoveButton() {
        clearNotice();
        var m_Name = Name.text; // lấy key
        if (!string.IsNullOrWhiteSpace(m_Name)){ // kiểm tra xem có rỗng không
            if (scores.ContainsKey(m_Name)) // kiểm tra xem tồn tại không
            {
                scores.Remove(m_Name);
                setNotice(Color.green, "Đã xóa " + m_Name + " thành công!");
                UpdateListText();
            }
            else
            {
                setNotice(Color.red, "Không tìm thấy " + m_Name);
            }
        } else {
            setNotice(Color.red, "Chưa điền đúng Name ");
        }
    }

    void setNotice(Color set_color, string set_text)
    {
        Notice.color = set_color;
        Notice.text = set_text;
    }

    void clearNotice()
    {
        Notice.text = "";
    }

    void clearInput()
    {
        Name.text = "";
        Score.text = "";
    }

    private void UpdateListText()
    {
        StringBuilder sb = new StringBuilder();

        foreach (var pair in scores)
        {
            sb.AppendLine($"{pair.Key}: {pair.Value}");
        }

        List.text = sb.ToString();
        clearInput();
    }
}
