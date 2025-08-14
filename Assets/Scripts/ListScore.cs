using System;
using System.Collections.Generic;
using System.Security;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ListScore : MonoBehaviour
{
    public Button Add; // Lấy dữ liệu nút add
    public Button Edit; // lấy dữ liệu nút edit
    public Button Remove; // lấy dữ liệu nút remove
    public InputField Name; // lấy dữ liệu input name
    public InputField Score; // lấy dữ liệu input score
    public TextMeshProUGUI List; // lấy dữ liệu hiển thị danh sách Dictionary
    public Text Notice; // lấy dữ liệu thông báo 
    private Dictionary<string, int> scores = new Dictionary<string, int>(); // tạo Dictionary gồm kiểu string và int

    public void ClickAddButton() // xử lý khi ấn nút add
    {
        clearNotice(); // xóa thông báo cũ 
        var m_Name = Name.text; // lưu dữ liệu của input Name
        var m_Score = Score.text; // lưu dữ liệu của input Score 
        // 1. Kiểm tra xem Name và Score đã được điền đúng chưa ! 
        if (!string.IsNullOrWhiteSpace(m_Name) && int.TryParse(m_Score, out int true_Score)) // Kiểm tra nếu input name không rỗng và input score là dữ liệu có thể chuyển thành int thì lưu vào biến true_score
        {
            // Nếu hợp lệ thì tiến hành xử lý kiểm tra xem key tồn tại chưa , nếu chưa thì add , nếu rồi thì báo yêu cầu ấn edit
            if (scores.ContainsKey(m_Name))
            {
                // Trường hợp đã tồn tại thì hiển thị thông báo
                setNotice(Color.red, m_Name +" đã tồn tại vui lòng ấn edit để chỉnh sửa !");
            }
            else
            {
                // Trường hợp chưa tồn tại thì thêm , hiển thị thông báo , update lại danh sách hiển thị
                scores.Add(m_Name, true_Score);
                setNotice(Color.green, "Đã thêm danh sách thành công !");
                UpdateListText();
            }           
        }
        else
        {
            // thông báo nếu input sai kiểu dữ liệu
            setNotice(Color.red, "Chưa điền đúng Name và Score");
        }
    }

    public void ClickEditButton() { // xử lý nút edit
        clearNotice();
        var m_Name = Name.text;
        var m_Score = Score.text;
        // 1. Kiểm tra xem Name và Score đã được điền đúng chưa ! 
        if (!string.IsNullOrWhiteSpace(m_Name) && int.TryParse(m_Score, out int true_Score)) // Kiểm tra nếu input name không rỗng và input score là dữ liệu có thể chuyển thành int thì lưu vào biến true_score
        {
            // Nếu hợp lệ thì tiến hành xử lý kiểm tra xem key tồn tại chưa , nếu chưa thì báo add , nếu rồi thì chỉnh sửa
            if (scores.ContainsKey(m_Name))
            {
                // Trường hợp đã tồn tại
                scores[m_Name] = true_Score; // chỉnh sửa
                setNotice(Color.green, "Đã chỉnh sửa "+ m_Name +" thành công!"); // thông báo
                UpdateListText(); // update lại hiển thị
            }
            else
            {
                // trường hợp chưa có thì yêu cầu ấn add
                setNotice(Color.red, "Không tìm thấy "+ m_Name +" vui lòng ấn 'Add' để thêm !");
            }
        }
        else
        {
            // thông báo nếu input sai kiểu dữ liệu
            setNotice(Color.red, "Chưa điền đúng Name và Score");
        }
    }

    public void ClickRemoveButton() { // xử lý nút remove
        clearNotice();
        var m_Name = Name.text; // lấy key
        if (!string.IsNullOrWhiteSpace(m_Name)){ // kiểm tra xem có rỗng không
            if (scores.ContainsKey(m_Name)) // kiểm tra xem tồn tại không
            {
                scores.Remove(m_Name); // tồn tại thì xóa
                setNotice(Color.green, "Đã xóa " + m_Name + " thành công!"); // thông báo
                UpdateListText(); //update lại hiển thị
            }
            else
            {
                // không tồn tại thì thông báo
                setNotice(Color.red, "Không tìm thấy " + m_Name);
            }
        } else {
            // thông báo nếu input sai kiểu dữ liệu
            setNotice(Color.red, "Chưa điền đúng Name ");
        }
    }

    void setNotice(Color set_color, string set_text) // hàm hiển thị thông báo đầu vào là màu và text hiển thị
    {
        Notice.color = set_color; // màu
        Notice.text = set_text; // text
    }

    void clearNotice() // xóa thông báo
    {
        Notice.text = ""; // đưa nội dung về rỗng
    }

    void clearInput() // xóa đầu vào input
    {
        Name.text = ""; // đưa nội input name dung về rỗng
        Score.text = ""; // đưa nội input score dung về rỗng
    }

    private void UpdateListText() // hàm up date lại danh sách hiển thị
    {
        StringBuilder sb = new StringBuilder(); // tạo dữ liệu string

        foreach (var pair in scores) // vòng for để duyệt các phần từ trong Dictionary scores
        {
            sb.AppendLine($"{pair.Key}: {pair.Value}"); // add dữ liệu vào sb
        }

        List.text = sb.ToString(); // đưa dữ liệu hiển thị ở Text TMP
        clearInput();// clear input
    }
}
