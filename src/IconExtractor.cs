using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace Iconzinho
{
    /// <summary>
    /// Os ícones guardados num .exe ou .dll de qualquer programa, como .ico, na ordem da janela
    /// "Alterar Ícone": a posição aqui é o mesmo número que os atalhos usam (shell32.dll,4 é o 5º).
    /// Só lê: o arquivo é aberto como dados, nada dele roda.
    /// </summary>
    static class IconExtractor
    {
        const uint AsDatafile = 0x2, AsImageResource = 0x20;
        static readonly IntPtr RtIcon = (IntPtr)3, RtGroupIcon = (IntPtr)14;

        delegate bool EnumNames(IntPtr module, IntPtr type, IntPtr name, IntPtr param);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr LoadLibraryExW(string path, IntPtr file, uint flags);
        [DllImport("kernel32.dll")]
        static extern bool FreeLibrary(IntPtr module);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        static extern bool EnumResourceNamesW(IntPtr module, IntPtr type, EnumNames callback, IntPtr param);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr FindResourceW(IntPtr module, IntPtr name, IntPtr type);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr FindResourceW(IntPtr module, string name, IntPtr type);
        [DllImport("kernel32.dll")]
        static extern IntPtr LoadResource(IntPtr module, IntPtr found);
        [DllImport("kernel32.dll")]
        static extern IntPtr LockResource(IntPtr loaded);
        [DllImport("kernel32.dll")]
        static extern uint SizeofResource(IntPtr module, IntPtr found);

        /// <summary>
        /// Um .ico por ícone do arquivo, na ordem; null no lugar de um que esteja estragado, para os
        /// outros não mudarem de posição. Lista vazia se o arquivo não tem ícones.
        /// </summary>
        public static List<byte[]> Read(string path)
        {
            IntPtr module = LoadLibraryExW(path, IntPtr.Zero, AsDatafile | AsImageResource);
            if (module == IntPtr.Zero)
            {
                int code = Marshal.GetLastWin32Error();
                if (code == 2 || code == 3 || code == 5 || code == 32) throw new Win32Exception(code);
                throw new InvalidDataException(App.T("not a Windows program or library (.exe, .dll)", "não é um programa ou biblioteca do Windows (.exe, .dll)"));
            }
            try
            {
                // Mesma ordem do Windows: primeiro os grupos com nome, depois os numerados, em ordem crescente.
                List<object> names = new List<object>();
                EnumNames collect = (m, t, name, p) =>
                {
                    names.Add((name.ToInt64() & ~0xFFFFL) == 0 ? (object)name.ToInt32() : Marshal.PtrToStringUni(name));
                    return true;
                };
                EnumResourceNamesW(module, RtGroupIcon, collect, IntPtr.Zero); // falha também quando não há ícones
                GC.KeepAlive(collect);

                List<byte[]> icos = new List<byte[]>();
                foreach (object name in names)
                {
                    try
                    {
                        byte[] group = Copy(module, name is int ? FindResourceW(module, (IntPtr)(int)name, RtGroupIcon) : FindResourceW(module, (string)name, RtGroupIcon));
                        icos.Add(group == null ? null : IconLibrary.FromGroup(group, id => Copy(module, FindResourceW(module, (IntPtr)id, RtIcon))));
                    }
                    catch (Exception) { icos.Add(null); }
                }
                return icos;
            }
            finally { FreeLibrary(module); }
        }

        static byte[] Copy(IntPtr module, IntPtr found)
        {
            if (found == IntPtr.Zero) return null;
            uint size = SizeofResource(module, found);
            IntPtr data = LockResource(LoadResource(module, found));
            if (data == IntPtr.Zero || size == 0) return null;
            byte[] b = new byte[size];
            Marshal.Copy(data, b, 0, (int)size);
            return b;
        }
    }
}
