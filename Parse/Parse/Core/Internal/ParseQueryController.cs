using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Net;
using Il2CppSystem.Reflection;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Core.Internal
{
	// Token: 0x0200014C RID: 332
	public class ParseQueryController : Object
	{
		// Token: 0x06000C9D RID: 3229 RVA: 0x00042C5C File Offset: 0x00040E5C
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseQueryController(IParseCommandRunner commandRunner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandRunner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00042CC0 File Offset: 0x00040EC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028313, XrefRangeEnd = 1028333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<IEnumerable<IObjectState>> FindAsync<T>(ParseQuery<T> query, ParseUser user, CancellationToken cancellationToken) where T : ParseObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(query);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(user);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.MethodInfoStoreGeneric_FindAsync_Public_Virtual_Final_New_Task_1_IEnumerable_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<IObjectState>>>(intPtr3) : null;
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00042D64 File Offset: 0x00040F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028333, XrefRangeEnd = 1028368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<int> CountAsync<T>(ParseQuery<T> query, ParseUser user, CancellationToken cancellationToken) where T : ParseObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(query);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(user);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.MethodInfoStoreGeneric_CountAsync_Public_Virtual_Final_New_Task_1_Int32_ParseQuery_1_T_ParseUser_CancellationToken_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00042E08 File Offset: 0x00041008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028368, XrefRangeEnd = 1028397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<IObjectState> FirstAsync<T>(ParseQuery<T> query, ParseUser user, CancellationToken cancellationToken) where T : ParseObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(query);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(user);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.MethodInfoStoreGeneric_FirstAsync_Public_Virtual_Final_New_Task_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x00042EAC File Offset: 0x000410AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1028438, RefRangeEnd = 1028441, XrefRangeStart = 1028397, XrefRangeEnd = 1028438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<IDictionary<string, Object>> FindAsync(string className, IDictionary<string, Object> parameters, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.NativeMethodInfoPtr_FindAsync_Private_Task_1_IDictionary_2_String_Object_String_IDictionary_2_String_Object_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IDictionary<string, Object>>>(intPtr3) : null;
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00042F68 File Offset: 0x00041168
		// Note: this type is marked as 'beforefieldinit'.
		static ParseQueryController()
		{
			Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseQueryController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr);
			ParseQueryController.NativeFieldInfoPtr_commandRunner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr, "commandRunner");
			ParseQueryController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr, 100664841);
			ParseQueryController.NativeMethodInfoPtr_FindAsync_Public_Virtual_Final_New_Task_1_IEnumerable_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr, 100664842);
			ParseQueryController.NativeMethodInfoPtr_CountAsync_Public_Virtual_Final_New_Task_1_Int32_ParseQuery_1_T_ParseUser_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr, 100664843);
			ParseQueryController.NativeMethodInfoPtr_FirstAsync_Public_Virtual_Final_New_Task_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr, 100664844);
			ParseQueryController.NativeMethodInfoPtr_FindAsync_Private_Task_1_IDictionary_2_String_Object_String_IDictionary_2_String_Object_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr, 100664845);
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00002409 File Offset: 0x00000609
		public ParseQueryController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x00043010 File Offset: 0x00041210
		// (set) Token: 0x06000CA5 RID: 3237 RVA: 0x00043044 File Offset: 0x00041244
		public unsafe IParseCommandRunner commandRunner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQueryController.NativeFieldInfoPtr_commandRunner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCommandRunner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseQueryController.NativeFieldInfoPtr_commandRunner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000893 RID: 2195
		private static readonly IntPtr NativeFieldInfoPtr_commandRunner;

		// Token: 0x04000894 RID: 2196
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0;

		// Token: 0x04000895 RID: 2197
		private static readonly IntPtr NativeMethodInfoPtr_FindAsync_Public_Virtual_Final_New_Task_1_IEnumerable_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0;

		// Token: 0x04000896 RID: 2198
		private static readonly IntPtr NativeMethodInfoPtr_CountAsync_Public_Virtual_Final_New_Task_1_Int32_ParseQuery_1_T_ParseUser_CancellationToken_0;

		// Token: 0x04000897 RID: 2199
		private static readonly IntPtr NativeMethodInfoPtr_FirstAsync_Public_Virtual_Final_New_Task_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0;

		// Token: 0x04000898 RID: 2200
		private static readonly IntPtr NativeMethodInfoPtr_FindAsync_Private_Task_1_IDictionary_2_String_Object_String_IDictionary_2_String_Object_String_CancellationToken_0;

		// Token: 0x0200014D RID: 333
		[ObfuscatedName("Parse.Core.Internal.ParseQueryController/<>c__2`1")]
		[Serializable]
		public sealed class __c__2<T> : Object where T : ParseObject
		{
			// Token: 0x06000CA6 RID: 3238 RVA: 0x0004306C File Offset: 0x0004126C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__2()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQueryController.__c__2<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.__c__2<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000CA7 RID: 3239 RVA: 0x000430B8 File Offset: 0x000412B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028213, XrefRangeEnd = 1028244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<IObjectState> _FindAsync_b__2_0(Task<IDictionary<string, Object>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.__c__2<T>.NativeMethodInfoPtr__FindAsync_b__2_0_Internal_IEnumerable_1_IObjectState_Task_1_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IObjectState>>(intPtr3) : null;
				}
			}

			// Token: 0x06000CA8 RID: 3240 RVA: 0x00043128 File Offset: 0x00041328
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028244, XrefRangeEnd = 1028263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IObjectState _FindAsync_b__2_1(Object item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.__c__2<T>.NativeMethodInfoPtr__FindAsync_b__2_1_Internal_IObjectState_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
				}
			}

			// Token: 0x06000CA9 RID: 3241 RVA: 0x00043198 File Offset: 0x00041398
			// Note: this type is marked as 'beforefieldinit'.
			static __c__2()
			{
				Il2CppClassPointerStore<ParseQueryController.__c__2<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr, "<>c__2`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseQueryController.__c__2<T>>.NativeClassPtr);
				ParseQueryController.__c__2<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryController.__c__2<T>>.NativeClassPtr, "<>9");
				ParseQueryController.__c__2<T>.NativeFieldInfoPtr___9__2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryController.__c__2<T>>.NativeClassPtr, "<>9__2_1");
				ParseQueryController.__c__2<T>.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryController.__c__2<T>>.NativeClassPtr, "<>9__2_0");
				ParseQueryController.__c__2<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController.__c__2<T>>.NativeClassPtr, 100664847);
				ParseQueryController.__c__2<T>.NativeMethodInfoPtr__FindAsync_b__2_0_Internal_IEnumerable_1_IObjectState_Task_1_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController.__c__2<T>>.NativeClassPtr, 100664848);
				ParseQueryController.__c__2<T>.NativeMethodInfoPtr__FindAsync_b__2_1_Internal_IObjectState_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController.__c__2<T>>.NativeClassPtr, 100664849);
			}

			// Token: 0x06000CAA RID: 3242 RVA: 0x00002409 File Offset: 0x00000609
			public __c__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000358 RID: 856
			// (get) Token: 0x06000CAB RID: 3243 RVA: 0x00043278 File Offset: 0x00041478
			// (set) Token: 0x06000CAC RID: 3244 RVA: 0x000432A3 File Offset: 0x000414A3
			public unsafe static ParseQueryController.__c__2<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQueryController.__c__2<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseQueryController.__c__2<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQueryController.__c__2<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000359 RID: 857
			// (get) Token: 0x06000CAD RID: 3245 RVA: 0x000432B8 File Offset: 0x000414B8
			// (set) Token: 0x06000CAE RID: 3246 RVA: 0x000432E3 File Offset: 0x000414E3
			public unsafe static Func<Object, IObjectState> __9__2_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQueryController.__c__2<T>.NativeFieldInfoPtr___9__2_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, IObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQueryController.__c__2<T>.NativeFieldInfoPtr___9__2_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700035A RID: 858
			// (get) Token: 0x06000CAF RID: 3247 RVA: 0x000432F8 File Offset: 0x000414F8
			// (set) Token: 0x06000CB0 RID: 3248 RVA: 0x00043323 File Offset: 0x00041523
			public unsafe static Func<Task<IDictionary<string, Object>>, IEnumerable<IObjectState>> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQueryController.__c__2<T>.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IDictionary<string, Object>>, IEnumerable<IObjectState>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQueryController.__c__2<T>.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000899 RID: 2201
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400089A RID: 2202
			private static readonly IntPtr NativeFieldInfoPtr___9__2_1;

			// Token: 0x0400089B RID: 2203
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x0400089C RID: 2204
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400089D RID: 2205
			private static readonly IntPtr NativeMethodInfoPtr__FindAsync_b__2_0_Internal_IEnumerable_1_IObjectState_Task_1_IDictionary_2_String_Object_0;

			// Token: 0x0400089E RID: 2206
			private static readonly IntPtr NativeMethodInfoPtr__FindAsync_b__2_1_Internal_IObjectState_Object_0;
		}

		// Token: 0x0200014E RID: 334
		[ObfuscatedName("Parse.Core.Internal.ParseQueryController/<>c__3`1")]
		[Serializable]
		public sealed class __c__3<T> : Object where T : ParseObject
		{
			// Token: 0x06000CB1 RID: 3249 RVA: 0x00043338 File Offset: 0x00041538
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__3()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQueryController.__c__3<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.__c__3<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000CB2 RID: 3250 RVA: 0x00043384 File Offset: 0x00041584
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028263, XrefRangeEnd = 1028276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _CountAsync_b__3_0(Task<IDictionary<string, Object>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.__c__3<T>.NativeMethodInfoPtr__CountAsync_b__3_0_Internal_Int32_Task_1_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000CB3 RID: 3251 RVA: 0x000433EC File Offset: 0x000415EC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__3()
			{
				Il2CppClassPointerStore<ParseQueryController.__c__3<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr, "<>c__3`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseQueryController.__c__3<T>>.NativeClassPtr);
				ParseQueryController.__c__3<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryController.__c__3<T>>.NativeClassPtr, "<>9");
				ParseQueryController.__c__3<T>.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryController.__c__3<T>>.NativeClassPtr, "<>9__3_0");
				ParseQueryController.__c__3<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController.__c__3<T>>.NativeClassPtr, 100664851);
				ParseQueryController.__c__3<T>.NativeMethodInfoPtr__CountAsync_b__3_0_Internal_Int32_Task_1_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController.__c__3<T>>.NativeClassPtr, 100664852);
			}

			// Token: 0x06000CB4 RID: 3252 RVA: 0x00002409 File Offset: 0x00000609
			public __c__3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700035B RID: 859
			// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x000434A4 File Offset: 0x000416A4
			// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x000434CF File Offset: 0x000416CF
			public unsafe static ParseQueryController.__c__3<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQueryController.__c__3<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseQueryController.__c__3<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQueryController.__c__3<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700035C RID: 860
			// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x000434E4 File Offset: 0x000416E4
			// (set) Token: 0x06000CB8 RID: 3256 RVA: 0x0004350F File Offset: 0x0004170F
			public unsafe static Func<Task<IDictionary<string, Object>>, int> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQueryController.__c__3<T>.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IDictionary<string, Object>>, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQueryController.__c__3<T>.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400089F RID: 2207
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040008A0 RID: 2208
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x040008A1 RID: 2209
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008A2 RID: 2210
			private static readonly IntPtr NativeMethodInfoPtr__CountAsync_b__3_0_Internal_Int32_Task_1_IDictionary_2_String_Object_0;
		}

		// Token: 0x0200014F RID: 335
		[ObfuscatedName("Parse.Core.Internal.ParseQueryController/<>c__4`1")]
		[Serializable]
		public sealed class __c__4<T> : Object where T : ParseObject
		{
			// Token: 0x06000CB9 RID: 3257 RVA: 0x00043524 File Offset: 0x00041724
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__4()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQueryController.__c__4<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.__c__4<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000CBA RID: 3258 RVA: 0x00043570 File Offset: 0x00041770
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028276, XrefRangeEnd = 1028309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IObjectState _FirstAsync_b__4_0(Task<IDictionary<string, Object>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.__c__4<T>.NativeMethodInfoPtr__FirstAsync_b__4_0_Internal_IObjectState_Task_1_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
				}
			}

			// Token: 0x06000CBB RID: 3259 RVA: 0x000435E0 File Offset: 0x000417E0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__4()
			{
				Il2CppClassPointerStore<ParseQueryController.__c__4<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr, "<>c__4`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseQueryController.__c__4<T>>.NativeClassPtr);
				ParseQueryController.__c__4<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryController.__c__4<T>>.NativeClassPtr, "<>9");
				ParseQueryController.__c__4<T>.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryController.__c__4<T>>.NativeClassPtr, "<>9__4_0");
				ParseQueryController.__c__4<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController.__c__4<T>>.NativeClassPtr, 100664854);
				ParseQueryController.__c__4<T>.NativeMethodInfoPtr__FirstAsync_b__4_0_Internal_IObjectState_Task_1_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController.__c__4<T>>.NativeClassPtr, 100664855);
			}

			// Token: 0x06000CBC RID: 3260 RVA: 0x00002409 File Offset: 0x00000609
			public __c__4(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700035D RID: 861
			// (get) Token: 0x06000CBD RID: 3261 RVA: 0x00043698 File Offset: 0x00041898
			// (set) Token: 0x06000CBE RID: 3262 RVA: 0x000436C3 File Offset: 0x000418C3
			public unsafe static ParseQueryController.__c__4<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQueryController.__c__4<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseQueryController.__c__4<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQueryController.__c__4<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700035E RID: 862
			// (get) Token: 0x06000CBF RID: 3263 RVA: 0x000436D8 File Offset: 0x000418D8
			// (set) Token: 0x06000CC0 RID: 3264 RVA: 0x00043703 File Offset: 0x00041903
			public unsafe static Func<Task<IDictionary<string, Object>>, IObjectState> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQueryController.__c__4<T>.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IDictionary<string, Object>>, IObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQueryController.__c__4<T>.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008A3 RID: 2211
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040008A4 RID: 2212
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x040008A5 RID: 2213
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008A6 RID: 2214
			private static readonly IntPtr NativeMethodInfoPtr__FirstAsync_b__4_0_Internal_IObjectState_Task_1_IDictionary_2_String_Object_0;
		}

		// Token: 0x02000150 RID: 336
		[ObfuscatedName("Parse.Core.Internal.ParseQueryController/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique : Object
		{
			// Token: 0x06000CC1 RID: 3265 RVA: 0x00043718 File Offset: 0x00041918
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000CC2 RID: 3266 RVA: 0x00043764 File Offset: 0x00041964
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028309, XrefRangeEnd = 1028313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IDictionary<string, Object> _FindAsync_b__5_0(Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__FindAsync_b__5_0_Internal_IDictionary_2_String_Object_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
				}
			}

			// Token: 0x06000CC3 RID: 3267 RVA: 0x000437D4 File Offset: 0x000419D4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique()
			{
				Il2CppClassPointerStore<ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr);
				ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, "<>9");
				ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, "<>9__5_0");
				ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, 100664857);
				ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__FindAsync_b__5_0_Internal_IDictionary_2_String_Object_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, 100664858);
			}

			// Token: 0x06000CC4 RID: 3268 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700035F RID: 863
			// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x00043850 File Offset: 0x00041A50
			// (set) Token: 0x06000CC6 RID: 3270 RVA: 0x0004387B File Offset: 0x00041A7B
			public unsafe static ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000360 RID: 864
			// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x00043890 File Offset: 0x00041A90
			// (set) Token: 0x06000CC8 RID: 3272 RVA: 0x000438BB File Offset: 0x00041ABB
			public unsafe static Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IDictionary<string, Object>> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IDictionary<string, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQueryController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008A7 RID: 2215
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040008A8 RID: 2216
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x040008A9 RID: 2217
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008AA RID: 2218
			private static readonly IntPtr NativeMethodInfoPtr__FindAsync_b__5_0_Internal_IDictionary_2_String_Object_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0;
		}

		// Token: 0x02000151 RID: 337
		private sealed class MethodInfoStoreGeneric_FindAsync_Public_Virtual_Final_New_Task_1_IEnumerable_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0<T>
		{
			// Token: 0x040008AB RID: 2219
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryController.NativeMethodInfoPtr_FindAsync_Public_Virtual_Final_New_Task_1_IEnumerable_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0, Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000152 RID: 338
		private sealed class MethodInfoStoreGeneric_CountAsync_Public_Virtual_Final_New_Task_1_Int32_ParseQuery_1_T_ParseUser_CancellationToken_0<T>
		{
			// Token: 0x040008AC RID: 2220
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryController.NativeMethodInfoPtr_CountAsync_Public_Virtual_Final_New_Task_1_Int32_ParseQuery_1_T_ParseUser_CancellationToken_0, Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000153 RID: 339
		private sealed class MethodInfoStoreGeneric_FirstAsync_Public_Virtual_Final_New_Task_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0<T>
		{
			// Token: 0x040008AD RID: 2221
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryController.NativeMethodInfoPtr_FirstAsync_Public_Virtual_Final_New_Task_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0, Il2CppClassPointerStore<ParseQueryController>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
