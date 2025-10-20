using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FacilitadorDeEscala.Models;

namespace FacilitadorDeEscala.Services
{
    public class EscalaService
    {
        public List<int> GerarSequenciaDias(int totalDias)
        {
            if (totalDias != 30 && totalDias != 31)
                throw new ArgumentException("totalDias deve ser 30 ou 31");

            var list = new List<int>(totalDias);
            int endOfMonth = totalDias == 30 ? 30 : 31;

            for (int d = 16; d <= endOfMonth; d++) list.Add(d);
            for (int d = 1; d <= 15; d++) list.Add(d);

            return list;
        }

        public Dictionary<int, List<string>> GerarEscala(int totalDias, List<Funcionario> employees)
        {
            var daysSeq = GerarSequenciaDias(totalDias);
            int D = daysSeq.Count;

            var dayToIndex = new Dictionary<int, List<int>>();
            for (int i = 0; i < D; i++)
            {
                int val = daysSeq[i];
                if (!dayToIndex.ContainsKey(val)) dayToIndex[val] = new List<int>();
                dayToIndex[val].Add(i);
            }

            var folgasPorDia = new List<List<string>>(D);
            for (int i = 0; i < D; i++) folgasPorDia.Add(new List<string>());

            foreach (var f in employees)
            {
                f.FolgasNaEscala = new bool[D];
            }

            List<int> MapPreferredDayToIndices(int dia)
                => dayToIndex.ContainsKey(dia) ? dayToIndex[dia] : new List<int>();

            // 1) Tenta aplicar preferências
            foreach (var f in employees)
            {
                foreach (var dia in f.FolgasPreferenciais.Distinct())
                {
                    foreach (var idx in MapPreferredDayToIndices(dia))
                    {
                        if (f.FolgasNaEscala.Count(x => x) >= f.NumeroFolgas) break;
                        if (PodeColocarFolga(f, idx))
                        {
                            f.FolgasNaEscala[idx] = true;
                            folgasPorDia[idx].Add(f.Nome);
                        }
                    }
                }
            }

            // 2) Distribui folgas restantes balanceando
            bool progress = true;
            while (progress)
            {
                progress = false;
                foreach (var f in employees)
                {
                    int faltam = f.NumeroFolgas - f.FolgasNaEscala.Count(v => v);
                    if (faltam <= 0) continue;

                    var ordemDias = Enumerable.Range(0, D)
                        .OrderBy(i => folgasPorDia[i].Count)
                        .ThenBy(i => i)
                        .ToList();

                    foreach (var diaIdx in ordemDias)
                    {
                        if (PodeColocarFolga(f, diaIdx))
                        {
                            f.FolgasNaEscala[diaIdx] = true;
                            folgasPorDia[diaIdx].Add(f.Nome);
                            progress = true;
                            break; // fairness
                        }
                    }
                }
            }

            // 3) Garante janela de 7 dias com pelo menos 1 folga
            foreach (var f in employees)
            {
                GarantirJanela7Dias(f, folgasPorDia);
            }

            var result = new Dictionary<int, List<string>>();
            for (int i = 0; i < D; i++) result[i] = new List<string>(folgasPorDia[i]);
            return result;
        }

        private bool PodeColocarFolga(Funcionario f, int diaIdx)
        {
            if (f.FolgasNaEscala[diaIdx]) return false;
            if (f.FolgasNaEscala.Count(v => v) >= f.NumeroFolgas) return false;

            var temp = (bool[])f.FolgasNaEscala.Clone();
            temp[diaIdx] = true;

            if (ExcedeSeisDiasConsecutivos(temp, f.UltimaFolgaAnterior))
                return false;

            return true;
        }

        private bool ExcedeSeisDiasConsecutivos(bool[] folgas, int? ultimaFolgaAnterior)
        {
            int D = folgas.Length;

            // 1 = trabalho, 0 = folga
            var trabalho = folgas.Select(f => f ? 0 : 1).ToArray();

            int consecutive = 0;
            // Heurística simplificada; para precisão total, usar datas reais.
            if (ultimaFolgaAnterior.HasValue)
            {
                // Mantemos zero por simplicidade.
                consecutive = 0;
            }

            for (int i = 0; i < D; i++)
            {
                if (trabalho[i] == 1)
                {
                    consecutive++;
                    if (consecutive > 6) return true;
                }
                else
                {
                    consecutive = 0;
                }
            }
            return false;
        }

        private void GarantirJanela7Dias(Funcionario f, List<List<string>> folgasPorDia)
        {
            int D = f.FolgasNaEscala.Length;
            bool changed = true;
            int guard = 0;

            while (changed && guard < 50)
            {
                changed = false; guard++;
                for (int start = 0; start <= D - 7; start++)
                {
                    bool ok = false;
                    for (int k = 0; k < 7; k++)
                    {
                        if (f.FolgasNaEscala[start + k]) { ok = true; break; }
                    }
                    if (!ok)
                    {
                        int best = -1; int bestCount = int.MaxValue;
                        for (int k = 0; k < 7; k++)
                        {
                            int idx = start + k;
                            int count = folgasPorDia[idx].Count;
                            if (count < bestCount && !f.FolgasNaEscala[idx])
                            {
                                best = idx; bestCount = count;
                            }
                        }
                        if (best >= 0)
                        {
                            if (f.FolgasNaEscala.Count(v => v) < f.NumeroFolgas)
                            {
                                f.FolgasNaEscala[best] = true;
                                folgasPorDia[best].Add(f.Nome);
                                changed = true;
                            }
                        }
                    }
                }
            }
        }

        public string GerarCsv(int totalDias, List<Funcionario> employees)
        {
            var daysSeq = GerarSequenciaDias(totalDias);
            var sb = new StringBuilder();

            sb.Append("Nome;");
            for (int i = 0; i < daysSeq.Count; i++)
            {
                sb.Append(daysSeq[i]);
                if (i < daysSeq.Count - 1) sb.Append(";");
            }
            sb.AppendLine();

            foreach (var f in employees)
            {
                sb.Append(f.Nome + ";");
                for (int i = 0; i < daysSeq.Count; i++)
                {
                    sb.Append(f.FolgasNaEscala.Length > i && f.FolgasNaEscala[i] ? "F" : "-");
                    if (i < daysSeq.Count - 1) sb.Append(";");
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
