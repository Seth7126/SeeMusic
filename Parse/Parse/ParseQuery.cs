using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;
using Il2CppSystem.Text.RegularExpressions;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Core.Internal;

namespace Parse
{
	// Token: 0x0200007B RID: 123
	public class ParseQuery<T> : Object where T : ParseObject
	{
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0001913C File Offset: 0x0001733C
		public unsafe string ClassName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_get_ClassName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00019188 File Offset: 0x00017388
		public unsafe static IParseQueryController QueryController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014250, XrefRangeEnd = 1014258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_get_QueryController_Internal_Static_get_IParseQueryController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseQueryController>(intPtr3) : null;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x000191D0 File Offset: 0x000173D0
		public unsafe static IObjectSubclassingController SubclassingController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014258, XrefRangeEnd = 1014266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_get_SubclassingController_Internal_Static_get_IObjectSubclassingController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectSubclassingController>(intPtr3) : null;
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00019218 File Offset: 0x00017418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014266, XrefRangeEnd = 1014337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery(ParseQuery<T> source, IDictionary<string, Object> where = null, IEnumerable<string> replacementOrderBy = null, IEnumerable<string> thenBy = null, Nullable<int> skip = null, Nullable<int> limit = null, IEnumerable<string> includes = null, IEnumerable<string> selectedKeys = null, string redirectClassNameForKey = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(where);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(replacementOrderBy);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(thenBy);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(skip));
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(limit));
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(includes);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selectedKeys);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(redirectClassNameForKey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr__ctor_Private_Void_ParseQuery_1_T_IDictionary_2_String_Object_IEnumerable_1_String_IEnumerable_1_String_Nullable_1_Int32_Nullable_1_Int32_IEnumerable_1_String_IEnumerable_1_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00019348 File Offset: 0x00017548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014337, XrefRangeEnd = 1014363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HashSet<string> MergeIncludes(IEnumerable<string> includes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(includes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_MergeIncludes_Private_HashSet_1_String_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x000193B8 File Offset: 0x000175B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014363, XrefRangeEnd = 1014389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HashSet<string> MergeSelectedKeys(IEnumerable<string> selectedKeys)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(selectedKeys);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_MergeSelectedKeys_Private_HashSet_1_String_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00019428 File Offset: 0x00017628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014389, XrefRangeEnd = 1014452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary<string, Object> MergeWhereClauses(IDictionary<string, Object> where)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(where);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_MergeWhereClauses_Private_IDictionary_2_String_Object_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00019498 File Offset: 0x00017698
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1014461, RefRangeEnd = 1014466, XrefRangeStart = 1014452, XrefRangeEnd = 1014461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x000194E4 File Offset: 0x000176E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1014477, RefRangeEnd = 1014479, XrefRangeStart = 1014466, XrefRangeEnd = 1014477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery(string className)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00019548 File Offset: 0x00017748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014479, XrefRangeEnd = 1014547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseQuery<T> Or(IEnumerable<ParseQuery<T>> queries)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(queries);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_Or_Public_Static_ParseQuery_1_T_IEnumerable_1_ParseQuery_1_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x000195A8 File Offset: 0x000177A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014547, XrefRangeEnd = 1014558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> OrderBy(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_OrderBy_Public_ParseQuery_1_T_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00019618 File Offset: 0x00017818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014558, XrefRangeEnd = 1014572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> OrderByDescending(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_OrderByDescending_Public_ParseQuery_1_T_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00019688 File Offset: 0x00017888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014572, XrefRangeEnd = 1014583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> ThenBy(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_ThenBy_Public_ParseQuery_1_T_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x000196F8 File Offset: 0x000178F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014583, XrefRangeEnd = 1014597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> ThenByDescending(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_ThenByDescending_Public_ParseQuery_1_T_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00019768 File Offset: 0x00017968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014597, XrefRangeEnd = 1014608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> Include(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_Include_Public_ParseQuery_1_T_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x000197D8 File Offset: 0x000179D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014608, XrefRangeEnd = 1014619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> Select(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_Select_Public_ParseQuery_1_T_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00019848 File Offset: 0x00017A48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014619, XrefRangeEnd = 1014624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> Skip(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_Skip_Public_ParseQuery_1_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x000198B0 File Offset: 0x00017AB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014624, XrefRangeEnd = 1014629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> Limit(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_Limit_Public_ParseQuery_1_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00019918 File Offset: 0x00017B18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014629, XrefRangeEnd = 1014631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> RedirectClassName(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_RedirectClassName_Internal_ParseQuery_1_T_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00019988 File Offset: 0x00017B88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1014650, RefRangeEnd = 1014652, XrefRangeStart = 1014631, XrefRangeEnd = 1014650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereContainedIn<TIn>(string key, IEnumerable<TIn> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<TIn>.MethodInfoStoreGeneric_WhereContainedIn_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00019A10 File Offset: 0x00017C10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014652, XrefRangeEnd = 1014671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereContainsAll<TIn>(string key, IEnumerable<TIn> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<TIn>.MethodInfoStoreGeneric_WhereContainsAll_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00019A98 File Offset: 0x00017C98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014671, XrefRangeEnd = 1014690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereContains(string key, string substring)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(substring);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereContains_Public_ParseQuery_1_T_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00019B20 File Offset: 0x00017D20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014690, XrefRangeEnd = 1014712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereDoesNotExist(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereDoesNotExist_Public_ParseQuery_1_T_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00019B90 File Offset: 0x00017D90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014712, XrefRangeEnd = 1014731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereDoesNotMatchQuery<TOther>(string key, ParseQuery<TOther> query) where TOther : ParseObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(query);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<TOther>.MethodInfoStoreGeneric_WhereDoesNotMatchQuery_Public_ParseQuery_1_T_String_ParseQuery_1_TOther_0.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00019C18 File Offset: 0x00017E18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014731, XrefRangeEnd = 1014753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereEndsWith(string key, string suffix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(suffix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereEndsWith_Public_ParseQuery_1_T_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00019CA0 File Offset: 0x00017EA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014753, XrefRangeEnd = 1014764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereEqualTo(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereEqualTo_Public_ParseQuery_1_T_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00019D28 File Offset: 0x00017F28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014764, XrefRangeEnd = 1014786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereExists(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereExists_Public_ParseQuery_1_T_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00019D98 File Offset: 0x00017F98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014786, XrefRangeEnd = 1014805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereGreaterThan(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereGreaterThan_Public_ParseQuery_1_T_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00019E20 File Offset: 0x00018020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014805, XrefRangeEnd = 1014824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereGreaterThanOrEqualTo(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereGreaterThanOrEqualTo_Public_ParseQuery_1_T_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00019EA8 File Offset: 0x000180A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014824, XrefRangeEnd = 1014843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereLessThan(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereLessThan_Public_ParseQuery_1_T_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00019F30 File Offset: 0x00018130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014843, XrefRangeEnd = 1014862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereLessThanOrEqualTo(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereLessThanOrEqualTo_Public_ParseQuery_1_T_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00019FB8 File Offset: 0x000181B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014862, XrefRangeEnd = 1014873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereMatches(string key, Regex regex, string modifiers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(regex);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(modifiers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereMatches_Public_ParseQuery_1_T_String_Regex_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0001A058 File Offset: 0x00018258
		[CallerCount(0)]
		public unsafe ParseQuery<T> WhereMatches(string key, Regex regex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(regex);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereMatches_Public_ParseQuery_1_T_String_Regex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001A0E0 File Offset: 0x000182E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014873, XrefRangeEnd = 1014878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereMatches(string key, string pattern, string modifiers = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(modifiers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereMatches_Public_ParseQuery_1_T_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001A180 File Offset: 0x00018380
		[CallerCount(0)]
		public unsafe ParseQuery<T> WhereMatches(string key, string pattern)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereMatches_Public_ParseQuery_1_T_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0001A208 File Offset: 0x00018408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014878, XrefRangeEnd = 1014909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereMatchesKeyInQuery<TOther>(string key, string keyInQuery, ParseQuery<TOther> query) where TOther : ParseObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(keyInQuery);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(query);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<TOther>.MethodInfoStoreGeneric_WhereMatchesKeyInQuery_Public_ParseQuery_1_T_String_String_ParseQuery_1_TOther_0.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001A2A8 File Offset: 0x000184A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014909, XrefRangeEnd = 1014940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereDoesNotMatchesKeyInQuery<TOther>(string key, string keyInQuery, ParseQuery<TOther> query) where TOther : ParseObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(keyInQuery);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(query);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<TOther>.MethodInfoStoreGeneric_WhereDoesNotMatchesKeyInQuery_Public_ParseQuery_1_T_String_String_ParseQuery_1_TOther_0.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001A348 File Offset: 0x00018548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014940, XrefRangeEnd = 1014959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereMatchesQuery<TOther>(string key, ParseQuery<TOther> query) where TOther : ParseObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(query);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<TOther>.MethodInfoStoreGeneric_WhereMatchesQuery_Public_ParseQuery_1_T_String_ParseQuery_1_TOther_0.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0001A3D0 File Offset: 0x000185D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014959, XrefRangeEnd = 1014981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereNear(string key, ParseGeoPoint point)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereNear_Public_ParseQuery_1_T_String_ParseGeoPoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0001A450 File Offset: 0x00018650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1014981, XrefRangeEnd = 1015000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereNotContainedIn<TIn>(string key, IEnumerable<TIn> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<TIn>.MethodInfoStoreGeneric_WhereNotContainedIn_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0001A4D8 File Offset: 0x000186D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015000, XrefRangeEnd = 1015019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereNotEqualTo(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereNotEqualTo_Public_ParseQuery_1_T_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001A560 File Offset: 0x00018760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015019, XrefRangeEnd = 1015041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereStartsWith(string key, string suffix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(suffix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereStartsWith_Public_ParseQuery_1_T_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0001A5E8 File Offset: 0x000187E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015041, XrefRangeEnd = 1015071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereWithinGeoBox(string key, ParseGeoPoint southwest, ParseGeoPoint northeast)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref southwest;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref northeast;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereWithinGeoBox_Public_ParseQuery_1_T_String_ParseGeoPoint_ParseGeoPoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0001A67C File Offset: 0x0001887C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015071, XrefRangeEnd = 1015093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereWithinDistance(string key, ParseGeoPoint point, ParseGeoDistance maxDistance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereWithinDistance_Public_ParseQuery_1_T_String_ParseGeoPoint_ParseGeoDistance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0001A710 File Offset: 0x00018910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015093, XrefRangeEnd = 1015118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQuery<T> WhereRelatedTo(ParseObject parent, string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_WhereRelatedTo_Internal_ParseQuery_1_T_ParseObject_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0001A798 File Offset: 0x00018998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015118, XrefRangeEnd = 1015122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<IEnumerable<T>> FindAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_FindAsync_Public_Task_1_IEnumerable_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001A7F0 File Offset: 0x000189F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1015130, RefRangeEnd = 1015131, XrefRangeStart = 1015122, XrefRangeEnd = 1015130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<IEnumerable<T>> FindAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_FindAsync_Public_Task_1_IEnumerable_1_T_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001A864 File Offset: 0x00018A64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015131, XrefRangeEnd = 1015135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<T> FirstOrDefaultAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_FirstOrDefaultAsync_Public_Task_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001A8BC File Offset: 0x00018ABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015135, XrefRangeEnd = 1015143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<T> FirstOrDefaultAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_FirstOrDefaultAsync_Public_Task_1_T_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001A930 File Offset: 0x00018B30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015143, XrefRangeEnd = 1015147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<T> FirstAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_FirstAsync_Public_Task_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0001A988 File Offset: 0x00018B88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015147, XrefRangeEnd = 1015159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<T> FirstAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_FirstAsync_Public_Task_1_T_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0001A9FC File Offset: 0x00018BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015159, XrefRangeEnd = 1015163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<int> CountAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_CountAsync_Public_Task_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0001AA54 File Offset: 0x00018C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015163, XrefRangeEnd = 1015169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<int> CountAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_CountAsync_Public_Task_1_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0001AAC8 File Offset: 0x00018CC8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1015173, RefRangeEnd = 1015176, XrefRangeStart = 1015169, XrefRangeEnd = 1015173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<T> GetAsync(string objectId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(objectId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_GetAsync_Public_Task_1_T_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0001AB38 File Offset: 0x00018D38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015176, XrefRangeEnd = 1015196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<T> GetAsync(string objectId, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(objectId);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_GetAsync_Public_Task_1_T_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001ABC4 File Offset: 0x00018DC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1015199, RefRangeEnd = 1015201, XrefRangeStart = 1015196, XrefRangeEnd = 1015199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetConstraint(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_GetConstraint_Internal_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0001AC34 File Offset: 0x00018E34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1015273, RefRangeEnd = 1015274, XrefRangeStart = 1015201, XrefRangeEnd = 1015273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary<string, Object> BuildParameters(bool includeClassName = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref includeClassName;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_BuildParameters_Internal_IDictionary_2_String_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0001AC9C File Offset: 0x00018E9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015274, XrefRangeEnd = 1015284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string RegexQuote(string input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_RegexQuote_Private_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0001AD00 File Offset: 0x00018F00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015284, XrefRangeEnd = 1015296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetRegexOptions(Regex regex, string modifiers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(modifiers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_GetRegexOptions_Private_String_Regex_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0001AD7C File Offset: 0x00018F7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015296, XrefRangeEnd = 1015312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary<string, Object> EncodeRegex(Regex regex, string modifiers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(modifiers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_EncodeRegex_Private_IDictionary_2_String_Object_Regex_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001AE04 File Offset: 0x00019004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015312, XrefRangeEnd = 1015315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureNotInstallationQuery()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr_EnsureNotInstallationQuery_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0001AE48 File Offset: 0x00019048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015315, XrefRangeEnd = 1015338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseQuery<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001AEBC File Offset: 0x000190BC
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseQuery<T>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001AF18 File Offset: 0x00019118
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015338, XrefRangeEnd = 1015344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<T> _FindAsync_b__57_0(Task<IEnumerable<IObjectState>> t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr__FindAsync_b__57_0_Private_IEnumerable_1_T_Task_1_IEnumerable_1_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001AF88 File Offset: 0x00019188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015344, XrefRangeEnd = 1015347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T _FindAsync_b__57_1(IObjectState state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr__FindAsync_b__57_1_Private_T_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001AFEC File Offset: 0x000191EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015347, XrefRangeEnd = 1015353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T _FirstOrDefaultAsync_b__59_0(Task<IObjectState> t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.NativeMethodInfoPtr__FirstOrDefaultAsync_b__59_0_Private_T_Task_1_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0001B050 File Offset: 0x00019250
		// Note: this type is marked as 'beforefieldinit'.
		static ParseQuery()
		{
			Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseQuery`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr);
			ParseQuery<T>.NativeFieldInfoPtr_className = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, "className");
			ParseQuery<T>.NativeFieldInfoPtr_where = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, "where");
			ParseQuery<T>.NativeFieldInfoPtr_orderBy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, "orderBy");
			ParseQuery<T>.NativeFieldInfoPtr_includes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, "includes");
			ParseQuery<T>.NativeFieldInfoPtr_selectedKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, "selectedKeys");
			ParseQuery<T>.NativeFieldInfoPtr_redirectClassNameForKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, "redirectClassNameForKey");
			ParseQuery<T>.NativeFieldInfoPtr_skip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, "skip");
			ParseQuery<T>.NativeFieldInfoPtr_limit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, "limit");
			ParseQuery<T>.NativeMethodInfoPtr_get_ClassName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663843);
			ParseQuery<T>.NativeMethodInfoPtr_get_QueryController_Internal_Static_get_IParseQueryController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663844);
			ParseQuery<T>.NativeMethodInfoPtr_get_SubclassingController_Internal_Static_get_IObjectSubclassingController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663845);
			ParseQuery<T>.NativeMethodInfoPtr__ctor_Private_Void_ParseQuery_1_T_IDictionary_2_String_Object_IEnumerable_1_String_IEnumerable_1_String_Nullable_1_Int32_Nullable_1_Int32_IEnumerable_1_String_IEnumerable_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663846);
			ParseQuery<T>.NativeMethodInfoPtr_MergeIncludes_Private_HashSet_1_String_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663847);
			ParseQuery<T>.NativeMethodInfoPtr_MergeSelectedKeys_Private_HashSet_1_String_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663848);
			ParseQuery<T>.NativeMethodInfoPtr_MergeWhereClauses_Private_IDictionary_2_String_Object_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663849);
			ParseQuery<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663850);
			ParseQuery<T>.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663851);
			ParseQuery<T>.NativeMethodInfoPtr_Or_Public_Static_ParseQuery_1_T_IEnumerable_1_ParseQuery_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663852);
			ParseQuery<T>.NativeMethodInfoPtr_OrderBy_Public_ParseQuery_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663853);
			ParseQuery<T>.NativeMethodInfoPtr_OrderByDescending_Public_ParseQuery_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663854);
			ParseQuery<T>.NativeMethodInfoPtr_ThenBy_Public_ParseQuery_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663855);
			ParseQuery<T>.NativeMethodInfoPtr_ThenByDescending_Public_ParseQuery_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663856);
			ParseQuery<T>.NativeMethodInfoPtr_Include_Public_ParseQuery_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663857);
			ParseQuery<T>.NativeMethodInfoPtr_Select_Public_ParseQuery_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663858);
			ParseQuery<T>.NativeMethodInfoPtr_Skip_Public_ParseQuery_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663859);
			ParseQuery<T>.NativeMethodInfoPtr_Limit_Public_ParseQuery_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663860);
			ParseQuery<T>.NativeMethodInfoPtr_RedirectClassName_Internal_ParseQuery_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663861);
			ParseQuery<T>.NativeMethodInfoPtr_WhereContainedIn_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663862);
			ParseQuery<T>.NativeMethodInfoPtr_WhereContainsAll_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663863);
			ParseQuery<T>.NativeMethodInfoPtr_WhereContains_Public_ParseQuery_1_T_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663864);
			ParseQuery<T>.NativeMethodInfoPtr_WhereDoesNotExist_Public_ParseQuery_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663865);
			ParseQuery<T>.NativeMethodInfoPtr_WhereDoesNotMatchQuery_Public_ParseQuery_1_T_String_ParseQuery_1_TOther_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663866);
			ParseQuery<T>.NativeMethodInfoPtr_WhereEndsWith_Public_ParseQuery_1_T_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663867);
			ParseQuery<T>.NativeMethodInfoPtr_WhereEqualTo_Public_ParseQuery_1_T_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663868);
			ParseQuery<T>.NativeMethodInfoPtr_WhereExists_Public_ParseQuery_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663869);
			ParseQuery<T>.NativeMethodInfoPtr_WhereGreaterThan_Public_ParseQuery_1_T_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663870);
			ParseQuery<T>.NativeMethodInfoPtr_WhereGreaterThanOrEqualTo_Public_ParseQuery_1_T_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663871);
			ParseQuery<T>.NativeMethodInfoPtr_WhereLessThan_Public_ParseQuery_1_T_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663872);
			ParseQuery<T>.NativeMethodInfoPtr_WhereLessThanOrEqualTo_Public_ParseQuery_1_T_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663873);
			ParseQuery<T>.NativeMethodInfoPtr_WhereMatches_Public_ParseQuery_1_T_String_Regex_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663874);
			ParseQuery<T>.NativeMethodInfoPtr_WhereMatches_Public_ParseQuery_1_T_String_Regex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663875);
			ParseQuery<T>.NativeMethodInfoPtr_WhereMatches_Public_ParseQuery_1_T_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663876);
			ParseQuery<T>.NativeMethodInfoPtr_WhereMatches_Public_ParseQuery_1_T_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663877);
			ParseQuery<T>.NativeMethodInfoPtr_WhereMatchesKeyInQuery_Public_ParseQuery_1_T_String_String_ParseQuery_1_TOther_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663878);
			ParseQuery<T>.NativeMethodInfoPtr_WhereDoesNotMatchesKeyInQuery_Public_ParseQuery_1_T_String_String_ParseQuery_1_TOther_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663879);
			ParseQuery<T>.NativeMethodInfoPtr_WhereMatchesQuery_Public_ParseQuery_1_T_String_ParseQuery_1_TOther_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663880);
			ParseQuery<T>.NativeMethodInfoPtr_WhereNear_Public_ParseQuery_1_T_String_ParseGeoPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663881);
			ParseQuery<T>.NativeMethodInfoPtr_WhereNotContainedIn_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663882);
			ParseQuery<T>.NativeMethodInfoPtr_WhereNotEqualTo_Public_ParseQuery_1_T_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663883);
			ParseQuery<T>.NativeMethodInfoPtr_WhereStartsWith_Public_ParseQuery_1_T_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663884);
			ParseQuery<T>.NativeMethodInfoPtr_WhereWithinGeoBox_Public_ParseQuery_1_T_String_ParseGeoPoint_ParseGeoPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663885);
			ParseQuery<T>.NativeMethodInfoPtr_WhereWithinDistance_Public_ParseQuery_1_T_String_ParseGeoPoint_ParseGeoDistance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663886);
			ParseQuery<T>.NativeMethodInfoPtr_WhereRelatedTo_Internal_ParseQuery_1_T_ParseObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663887);
			ParseQuery<T>.NativeMethodInfoPtr_FindAsync_Public_Task_1_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663888);
			ParseQuery<T>.NativeMethodInfoPtr_FindAsync_Public_Task_1_IEnumerable_1_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663889);
			ParseQuery<T>.NativeMethodInfoPtr_FirstOrDefaultAsync_Public_Task_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663890);
			ParseQuery<T>.NativeMethodInfoPtr_FirstOrDefaultAsync_Public_Task_1_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663891);
			ParseQuery<T>.NativeMethodInfoPtr_FirstAsync_Public_Task_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663892);
			ParseQuery<T>.NativeMethodInfoPtr_FirstAsync_Public_Task_1_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663893);
			ParseQuery<T>.NativeMethodInfoPtr_CountAsync_Public_Task_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663894);
			ParseQuery<T>.NativeMethodInfoPtr_CountAsync_Public_Task_1_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663895);
			ParseQuery<T>.NativeMethodInfoPtr_GetAsync_Public_Task_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663896);
			ParseQuery<T>.NativeMethodInfoPtr_GetAsync_Public_Task_1_T_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663897);
			ParseQuery<T>.NativeMethodInfoPtr_GetConstraint_Internal_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663898);
			ParseQuery<T>.NativeMethodInfoPtr_BuildParameters_Internal_IDictionary_2_String_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663899);
			ParseQuery<T>.NativeMethodInfoPtr_RegexQuote_Private_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663900);
			ParseQuery<T>.NativeMethodInfoPtr_GetRegexOptions_Private_String_Regex_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663901);
			ParseQuery<T>.NativeMethodInfoPtr_EncodeRegex_Private_IDictionary_2_String_Object_Regex_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663902);
			ParseQuery<T>.NativeMethodInfoPtr_EnsureNotInstallationQuery_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663903);
			ParseQuery<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663904);
			ParseQuery<T>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663905);
			ParseQuery<T>.NativeMethodInfoPtr__FindAsync_b__57_0_Private_IEnumerable_1_T_Task_1_IEnumerable_1_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663906);
			ParseQuery<T>.NativeMethodInfoPtr__FindAsync_b__57_1_Private_T_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663907);
			ParseQuery<T>.NativeMethodInfoPtr__FirstOrDefaultAsync_b__59_0_Private_T_Task_1_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, 100663908);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00002409 File Offset: 0x00000609
		public ParseQuery(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0001B684 File Offset: 0x00019884
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x0001B6AD File Offset: 0x000198AD
		public unsafe string className
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_className);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_className), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0001B6D4 File Offset: 0x000198D4
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x0001B708 File Offset: 0x00019908
		public unsafe Dictionary<string, Object> where
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_where);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_where), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0001B730 File Offset: 0x00019930
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x0001B764 File Offset: 0x00019964
		public unsafe ReadOnlyCollection<string> orderBy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_orderBy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_orderBy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0001B78C File Offset: 0x0001998C
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x0001B7C0 File Offset: 0x000199C0
		public unsafe ReadOnlyCollection<string> includes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_includes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_includes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x0001B7E8 File Offset: 0x000199E8
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x0001B81C File Offset: 0x00019A1C
		public unsafe ReadOnlyCollection<string> selectedKeys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_selectedKeys);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_selectedKeys), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0001B844 File Offset: 0x00019A44
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x0001B86D File Offset: 0x00019A6D
		public unsafe string redirectClassNameForKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_redirectClassNameForKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_redirectClassNameForKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x0001B894 File Offset: 0x00019A94
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x0001B8C6 File Offset: 0x00019AC6
		public Nullable<int> skip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_skip);
				return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_skip), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0001B8FC File Offset: 0x00019AFC
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x0001B92E File Offset: 0x00019B2E
		public Nullable<int> limit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_limit);
				return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQuery<T>.NativeFieldInfoPtr_limit), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeFieldInfoPtr_className;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeFieldInfoPtr_where;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeFieldInfoPtr_orderBy;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeFieldInfoPtr_includes;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeFieldInfoPtr_selectedKeys;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeFieldInfoPtr_redirectClassNameForKey;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeFieldInfoPtr_skip;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeFieldInfoPtr_limit;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeMethodInfoPtr_get_ClassName_Internal_get_String_0;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_get_QueryController_Internal_Static_get_IParseQueryController_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_get_SubclassingController_Internal_Static_get_IObjectSubclassingController_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_ParseQuery_1_T_IDictionary_2_String_Object_IEnumerable_1_String_IEnumerable_1_String_Nullable_1_Int32_Nullable_1_Int32_IEnumerable_1_String_IEnumerable_1_String_String_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_MergeIncludes_Private_HashSet_1_String_IEnumerable_1_String_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_MergeSelectedKeys_Private_HashSet_1_String_IEnumerable_1_String_0;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeMethodInfoPtr_MergeWhereClauses_Private_IDictionary_2_String_Object_IDictionary_2_String_Object_0;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeMethodInfoPtr_Or_Public_Static_ParseQuery_1_T_IEnumerable_1_ParseQuery_1_T_0;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeMethodInfoPtr_OrderBy_Public_ParseQuery_1_T_String_0;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeMethodInfoPtr_OrderByDescending_Public_ParseQuery_1_T_String_0;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeMethodInfoPtr_ThenBy_Public_ParseQuery_1_T_String_0;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeMethodInfoPtr_ThenByDescending_Public_ParseQuery_1_T_String_0;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr_Include_Public_ParseQuery_1_T_String_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeMethodInfoPtr_Select_Public_ParseQuery_1_T_String_0;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr_Skip_Public_ParseQuery_1_T_Int32_0;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_Limit_Public_ParseQuery_1_T_Int32_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_RedirectClassName_Internal_ParseQuery_1_T_String_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeMethodInfoPtr_WhereContainedIn_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeMethodInfoPtr_WhereContainsAll_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeMethodInfoPtr_WhereContains_Public_ParseQuery_1_T_String_String_0;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeMethodInfoPtr_WhereDoesNotExist_Public_ParseQuery_1_T_String_0;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeMethodInfoPtr_WhereDoesNotMatchQuery_Public_ParseQuery_1_T_String_ParseQuery_1_TOther_0;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeMethodInfoPtr_WhereEndsWith_Public_ParseQuery_1_T_String_String_0;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeMethodInfoPtr_WhereEqualTo_Public_ParseQuery_1_T_String_Object_0;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeMethodInfoPtr_WhereExists_Public_ParseQuery_1_T_String_0;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeMethodInfoPtr_WhereGreaterThan_Public_ParseQuery_1_T_String_Object_0;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeMethodInfoPtr_WhereGreaterThanOrEqualTo_Public_ParseQuery_1_T_String_Object_0;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeMethodInfoPtr_WhereLessThan_Public_ParseQuery_1_T_String_Object_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_WhereLessThanOrEqualTo_Public_ParseQuery_1_T_String_Object_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_WhereMatches_Public_ParseQuery_1_T_String_Regex_String_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_WhereMatches_Public_ParseQuery_1_T_String_Regex_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_WhereMatches_Public_ParseQuery_1_T_String_String_String_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_WhereMatches_Public_ParseQuery_1_T_String_String_0;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeMethodInfoPtr_WhereMatchesKeyInQuery_Public_ParseQuery_1_T_String_String_ParseQuery_1_TOther_0;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr_WhereDoesNotMatchesKeyInQuery_Public_ParseQuery_1_T_String_String_ParseQuery_1_TOther_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr_WhereMatchesQuery_Public_ParseQuery_1_T_String_ParseQuery_1_TOther_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_WhereNear_Public_ParseQuery_1_T_String_ParseGeoPoint_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_WhereNotContainedIn_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_WhereNotEqualTo_Public_ParseQuery_1_T_String_Object_0;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeMethodInfoPtr_WhereStartsWith_Public_ParseQuery_1_T_String_String_0;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeMethodInfoPtr_WhereWithinGeoBox_Public_ParseQuery_1_T_String_ParseGeoPoint_ParseGeoPoint_0;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeMethodInfoPtr_WhereWithinDistance_Public_ParseQuery_1_T_String_ParseGeoPoint_ParseGeoDistance_0;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_WhereRelatedTo_Internal_ParseQuery_1_T_ParseObject_String_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_FindAsync_Public_Task_1_IEnumerable_1_T_0;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeMethodInfoPtr_FindAsync_Public_Task_1_IEnumerable_1_T_CancellationToken_0;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeMethodInfoPtr_FirstOrDefaultAsync_Public_Task_1_T_0;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeMethodInfoPtr_FirstOrDefaultAsync_Public_Task_1_T_CancellationToken_0;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeMethodInfoPtr_FirstAsync_Public_Task_1_T_0;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeMethodInfoPtr_FirstAsync_Public_Task_1_T_CancellationToken_0;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeMethodInfoPtr_CountAsync_Public_Task_1_Int32_0;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeMethodInfoPtr_CountAsync_Public_Task_1_Int32_CancellationToken_0;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeMethodInfoPtr_GetAsync_Public_Task_1_T_String_0;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeMethodInfoPtr_GetAsync_Public_Task_1_T_String_CancellationToken_0;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeMethodInfoPtr_GetConstraint_Internal_Object_String_0;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeMethodInfoPtr_BuildParameters_Internal_IDictionary_2_String_Object_Boolean_0;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeMethodInfoPtr_RegexQuote_Private_String_String_0;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeMethodInfoPtr_GetRegexOptions_Private_String_Regex_String_0;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeMethodInfoPtr_EncodeRegex_Private_IDictionary_2_String_Object_Regex_String_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeMethodInfoPtr_EnsureNotInstallationQuery_Private_Void_0;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr__FindAsync_b__57_0_Private_IEnumerable_1_T_Task_1_IEnumerable_1_IObjectState_0;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr__FindAsync_b__57_1_Private_T_IObjectState_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr__FirstOrDefaultAsync_b__59_0_Private_T_Task_1_IObjectState_0;

		// Token: 0x0200007C RID: 124
		[ObfuscatedName("Parse.ParseQuery`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique : Object
		{
			// Token: 0x060004D3 RID: 1235 RVA: 0x0001B964 File Offset: 0x00019B64
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004D4 RID: 1236 RVA: 0x0001B9B0 File Offset: 0x00019BB0
			[CallerCount(0)]
			public unsafe T _FirstAsync_b__61_0(Task<T> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeMethodInfoPtr__FirstAsync_b__61_0_Internal_T_Task_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x060004D5 RID: 1237 RVA: 0x0001BA14 File Offset: 0x00019C14
			[CallerCount(0)]
			public unsafe T _GetAsync_b__65_0(Task<IEnumerable<T>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeMethodInfoPtr__GetAsync_b__65_0_Internal_T_Task_1_IEnumerable_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x060004D6 RID: 1238 RVA: 0x0001BA78 File Offset: 0x00019C78
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique()
			{
				Il2CppClassPointerStore<ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseQuery<T>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique>.NativeClassPtr);
				ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique>.NativeClassPtr, "<>9");
				ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeFieldInfoPtr___9__61_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique>.NativeClassPtr, "<>9__61_0");
				ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeFieldInfoPtr___9__65_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique>.NativeClassPtr, "<>9__65_0");
				ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique>.NativeClassPtr, 100663910);
				ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeMethodInfoPtr__FirstAsync_b__61_0_Internal_T_Task_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique>.NativeClassPtr, 100663911);
				ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeMethodInfoPtr__GetAsync_b__65_0_Internal_T_Task_1_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique>.NativeClassPtr, 100663912);
			}

			// Token: 0x060004D7 RID: 1239 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000145 RID: 325
			// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0001BB58 File Offset: 0x00019D58
			// (set) Token: 0x060004D9 RID: 1241 RVA: 0x0001BB83 File Offset: 0x00019D83
			public unsafe static ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000146 RID: 326
			// (get) Token: 0x060004DA RID: 1242 RVA: 0x0001BB98 File Offset: 0x00019D98
			// (set) Token: 0x060004DB RID: 1243 RVA: 0x0001BBC3 File Offset: 0x00019DC3
			public unsafe static Func<Task<T>, T> __9__61_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeFieldInfoPtr___9__61_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<T>, T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeFieldInfoPtr___9__61_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000147 RID: 327
			// (get) Token: 0x060004DC RID: 1244 RVA: 0x0001BBD8 File Offset: 0x00019DD8
			// (set) Token: 0x060004DD RID: 1245 RVA: 0x0001BC03 File Offset: 0x00019E03
			public unsafe static Func<Task<IEnumerable<T>>, T> __9__65_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeFieldInfoPtr___9__65_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IEnumerable<T>>, T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQuery<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2TaIE1TFu2Unique.NativeFieldInfoPtr___9__65_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400038C RID: 908
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400038D RID: 909
			private static readonly IntPtr NativeFieldInfoPtr___9__61_0;

			// Token: 0x0400038E RID: 910
			private static readonly IntPtr NativeFieldInfoPtr___9__65_0;

			// Token: 0x0400038F RID: 911
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000390 RID: 912
			private static readonly IntPtr NativeMethodInfoPtr__FirstAsync_b__61_0_Internal_T_Task_1_T_0;

			// Token: 0x04000391 RID: 913
			private static readonly IntPtr NativeMethodInfoPtr__GetAsync_b__65_0_Internal_T_Task_1_IEnumerable_1_T_0;
		}

		// Token: 0x0200007D RID: 125
		private sealed class MethodInfoStoreGeneric_WhereContainedIn_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0
		{
			// Token: 0x04000392 RID: 914
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQuery<TIn>.NativeMethodInfoPtr_WhereContainedIn_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0, Il2CppClassPointerStore<ParseQuery<TIn>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TIn>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007E RID: 126
		private sealed class MethodInfoStoreGeneric_WhereContainsAll_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0
		{
			// Token: 0x04000393 RID: 915
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQuery<TIn>.NativeMethodInfoPtr_WhereContainsAll_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0, Il2CppClassPointerStore<ParseQuery<TIn>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TIn>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007F RID: 127
		private sealed class MethodInfoStoreGeneric_WhereDoesNotMatchQuery_Public_ParseQuery_1_T_String_ParseQuery_1_TOther_0
		{
			// Token: 0x04000394 RID: 916
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQuery<TOther>.NativeMethodInfoPtr_WhereDoesNotMatchQuery_Public_ParseQuery_1_T_String_ParseQuery_1_TOther_0, Il2CppClassPointerStore<ParseQuery<TOther>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOther>.NativeClassPtr)) }))));
		}

		// Token: 0x02000080 RID: 128
		private sealed class MethodInfoStoreGeneric_WhereMatchesKeyInQuery_Public_ParseQuery_1_T_String_String_ParseQuery_1_TOther_0
		{
			// Token: 0x04000395 RID: 917
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQuery<TOther>.NativeMethodInfoPtr_WhereMatchesKeyInQuery_Public_ParseQuery_1_T_String_String_ParseQuery_1_TOther_0, Il2CppClassPointerStore<ParseQuery<TOther>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOther>.NativeClassPtr)) }))));
		}

		// Token: 0x02000081 RID: 129
		private sealed class MethodInfoStoreGeneric_WhereDoesNotMatchesKeyInQuery_Public_ParseQuery_1_T_String_String_ParseQuery_1_TOther_0
		{
			// Token: 0x04000396 RID: 918
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQuery<TOther>.NativeMethodInfoPtr_WhereDoesNotMatchesKeyInQuery_Public_ParseQuery_1_T_String_String_ParseQuery_1_TOther_0, Il2CppClassPointerStore<ParseQuery<TOther>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOther>.NativeClassPtr)) }))));
		}

		// Token: 0x02000082 RID: 130
		private sealed class MethodInfoStoreGeneric_WhereMatchesQuery_Public_ParseQuery_1_T_String_ParseQuery_1_TOther_0
		{
			// Token: 0x04000397 RID: 919
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQuery<TOther>.NativeMethodInfoPtr_WhereMatchesQuery_Public_ParseQuery_1_T_String_ParseQuery_1_TOther_0, Il2CppClassPointerStore<ParseQuery<TOther>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOther>.NativeClassPtr)) }))));
		}

		// Token: 0x02000083 RID: 131
		private sealed class MethodInfoStoreGeneric_WhereNotContainedIn_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0
		{
			// Token: 0x04000398 RID: 920
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQuery<TIn>.NativeMethodInfoPtr_WhereNotContainedIn_Public_ParseQuery_1_T_String_IEnumerable_1_TIn_0, Il2CppClassPointerStore<ParseQuery<TIn>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TIn>.NativeClassPtr)) }))));
		}
	}
}
