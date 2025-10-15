import { useEffect, useState } from "react";
import { api } from "../services/api";
import '../output.css'

interface Task {
  id: number;
  name: string;
  isCompleted: boolean;
}

export function TaskList() {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [name, setTitle] = useState("");

  const fetchTasks = async () => {
    const res = await api.get("/tasks");
    setTasks(res.data);
  };

  const addTask = async () => {
    if (!name.trim()) return;
    await api.post("/tasks", { name, isCompleted: false });
    setTitle("");
    fetchTasks();
  };

  const deleteTask = async (id: number) => {
    await api.delete(`/tasks/${id}`);
    fetchTasks();
  };

  useEffect(() => {
    fetchTasks();
  }, []);

  return (
    <div className="p-4 max-w-md mx-auto">
      <h1 className="text-2xl mb-2 font-bold">Gestor de Tareas</h1>

      <div className="flex gap-2 mb-4">
        <input
          className="border p-2 flex-1"
          placeholder="Nueva tarea..."
          value={name}
          onChange={(e) => setTitle(e.target.value)}
        />
        <button className="bg-blue-500 text-white px-4 rounded" onClick={addTask}>
          Agregar
        </button>
      </div>

      <ul>
        {tasks.map((t) => (
          <li
            key={t.id}
            className="flex justify-between items-center border-b py-2"
          >
            <span>{t.name}</span>
            <button
              className="text-red-500"
              onClick={() => deleteTask(t.id)}
            >
              ✕
            </button>
          </li>
        ))}
      </ul>
    </div>
  );
}
