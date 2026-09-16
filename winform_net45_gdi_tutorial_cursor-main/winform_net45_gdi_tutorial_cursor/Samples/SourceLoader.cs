using System;
using System.IO;
using System.Windows.Forms;

namespace winform_net45_gdi_tutorial_cursor.Samples
{
    public static class SourceLoader
    {
        public static string Load(IGdiSample sample)
        {
            if (sample == null)
            {
                return string.Empty;
            }

            string relative = Path.Combine("Samples", sample.SourceFileName);
            string[] roots = new string[]
            {
                AppDomain.CurrentDomain.BaseDirectory,
                Application.StartupPath
            };

            for (int i = 0; i < roots.Length; i++)
            {
                string found = FindUpwards(roots[i], relative);
                if (found != null)
                {
                    return File.ReadAllText(found);
                }
            }

            return string.Format(
                "// 소스 파일을 찾을 수 없습니다: {0}{1}// 프로젝트 Samples 폴더 또는 출력 폴더 복사본을 확인하세요.",
                relative,
                Environment.NewLine);
        }

        private static string FindUpwards(string startDirectory, string relativePath)
        {
            string dir = startDirectory;
            for (int i = 0; i < 6 && !string.IsNullOrEmpty(dir); i++)
            {
                string candidate = Path.Combine(dir, relativePath);
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                DirectoryInfo parent = Directory.GetParent(dir);
                dir = parent != null ? parent.FullName : null;
            }

            return null;
        }
    }
}
