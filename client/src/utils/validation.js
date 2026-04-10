export const isValidEmail = (email) =>
  /\S+@\S+\.\S+/.test(email);

export const isValidPassword = (password) =>
  /^(?=.*[A-Z])(?=.*[!@#$%^&*]).{8,}$/.test(password);