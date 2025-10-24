using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LMA25.Domain;

namespace LMA25.Application;
public interface IRepository<T>{ Task<T> AddAsync(T entity, CancellationToken ct=default); Task<T?> GetAsync(Guid id, CancellationToken ct=default); Task<IReadOnlyList<T>> ListAsync(int skip=0,int take=100,CancellationToken ct=default); Task<T?> UpdateAsync(Guid id,T entity,CancellationToken ct=default); Task<bool> DeleteAsync(Guid id,CancellationToken ct=default); }
public record AiAnalysis(string Summary, List<string> SuggestedTags);
public interface IAiService{ Task<AiAnalysis> AnalyzeNoteAsync(string text, CancellationToken ct = default); }
