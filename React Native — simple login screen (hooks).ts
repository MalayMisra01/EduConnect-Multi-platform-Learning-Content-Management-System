// mobile-rn/App.js (snippet)
import React, { useState } from 'react';
import { View, TextInput, Button, Alert } from 'react-native';
export default function Login({ navigation }) {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const submit = async () => {
    const res = await fetch('https://api.example.com/api/auth/login', {
      method: 'POST', headers: {'Content-Type':'application/json'},
      body: JSON.stringify({ email, password })
    });
    if (!res.ok) return Alert.alert('Login failed');
    const data = await res.json();
    // store token (AsyncStorage) and navigate
  };
  return (
    <View>
      <TextInput placeholder="Email" value={email} onChangeText={setEmail} />
      <TextInput placeholder="Password" secureTextEntry value={password} onChangeText={setPassword} />
      <Button title="Login" onPress={submit} />
    </View>
  );
}
