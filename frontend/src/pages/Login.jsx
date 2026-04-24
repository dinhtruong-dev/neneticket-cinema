import { useState } from "react";
import { login, register } from "../services/authService";
import { useNavigate } from "react-router-dom";
import "../styles/login.css";

function AuthPage() {
  const [isLogin, setIsLogin] = useState(true);
  const [formData, setFormData] = useState({
    userName: "",
    email: "",
    password: "",
    fullName: ""
  });
  const navigate = useNavigate();

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (isLogin) {
        const res = await login({ 
            userName: formData.userName, 
            password: formData.password 
        });
        
        const token = res.token || res.data?.token;
        if (token) {
          localStorage.setItem("token", token);
          alert("Đăng nhập thành công!");
          navigate("/home");
        }
      } else {
        await register(formData);
        alert("Đăng ký thành công! Mời bạn đăng nhập.");
        setIsLogin(true);
      }
    } catch (err) {
      console.error(err);
      alert(err.response?.data?.message || "Thông tin không chính xác, vui lòng thử lại!");
    }
  };

  return (
    <div className="auth-container">
      <div className="auth-bg-overlay"></div>

      <div className="auth-card">
        <div className="auth-header">
          <h1 className="auth-logo">
            NENE<span>TICKET</span>
          </h1>
          <p>{isLogin ? "Chào mừng bạn quay trở lại" : "Đăng ký tài khoản NeneTicket"}</p>
        </div>

        <form onSubmit={handleSubmit} className="auth-form">
          {!isLogin && (
            <div className="input-group">
              <input
                name="fullName"
                type="text"
                placeholder="Họ và tên"
                className="auth-input"
                onChange={handleChange}
                required
              />
            </div>
          )}

          <div className="input-group">
            <input
              name="userName"
              type="text"
              placeholder="Tên đăng nhập"
              className="auth-input"
              onChange={handleChange}
              required
            />
          </div>

          {!isLogin && (
            <div className="input-group">
              <input
                name="email"
                type="email"
                placeholder="Email"
                className="auth-input"
                onChange={handleChange}
                required
              />
            </div>
          )}

          <div className="input-group">
            <input
              name="password"
              type="password"
              placeholder="Mật khẩu"
              className="auth-input"
              onChange={handleChange}
              required
            />
          </div>

          <button type="submit" className="auth-submit-btn">
            {isLogin ? "ĐĂNG NHẬP" : "ĐĂNG KÝ NGAY"}
          </button>
        </form>

        <div className="auth-switch">
          <span>{isLogin ? "Bạn chưa có tài khoản?" : "Đã có tài khoản?"}</span>
          <button onClick={() => setIsLogin(!isLogin)}>
            {isLogin ? "Đăng ký ngay" : "Đăng nhập tại đây"}
          </button>
        </div>
      </div>
    </div>
  );
}

export default AuthPage;