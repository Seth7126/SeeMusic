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
	// Token: 0x0200010A RID: 266
	public class ParseCloudCodeController : Object
	{
		// Token: 0x060009CF RID: 2511 RVA: 0x00033C24 File Offset: 0x00031E24
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseCloudCodeController(IParseCommandRunner commandRunner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCloudCodeController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandRunner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCloudCodeController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x00033C88 File Offset: 0x00031E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024154, XrefRangeEnd = 1024232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<T> CallFunctionAsync<T>(string name, IDictionary<string, Object> parameters, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCloudCodeController.MethodInfoStoreGeneric_CallFunctionAsync_Public_Virtual_Final_New_Task_1_T_String_IDictionary_2_String_Object_String_CancellationToken_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x00033D44 File Offset: 0x00031F44
		// Note: this type is marked as 'beforefieldinit'.
		static ParseCloudCodeController()
		{
			Il2CppClassPointerStore<ParseCloudCodeController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseCloudCodeController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCloudCodeController>.NativeClassPtr);
			ParseCloudCodeController.NativeFieldInfoPtr_commandRunner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCloudCodeController>.NativeClassPtr, "commandRunner");
			ParseCloudCodeController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCloudCodeController>.NativeClassPtr, 100664475);
			ParseCloudCodeController.NativeMethodInfoPtr_CallFunctionAsync_Public_Virtual_Final_New_Task_1_T_String_IDictionary_2_String_Object_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCloudCodeController>.NativeClassPtr, 100664476);
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00002409 File Offset: 0x00000609
		public ParseCloudCodeController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x00033DB0 File Offset: 0x00031FB0
		// (set) Token: 0x060009D4 RID: 2516 RVA: 0x00033DE4 File Offset: 0x00031FE4
		public unsafe IParseCommandRunner commandRunner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCloudCodeController.NativeFieldInfoPtr_commandRunner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCommandRunner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCloudCodeController.NativeFieldInfoPtr_commandRunner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006B8 RID: 1720
		private static readonly IntPtr NativeFieldInfoPtr_commandRunner;

		// Token: 0x040006B9 RID: 1721
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0;

		// Token: 0x040006BA RID: 1722
		private static readonly IntPtr NativeMethodInfoPtr_CallFunctionAsync_Public_Virtual_Final_New_Task_1_T_String_IDictionary_2_String_Object_String_CancellationToken_0;

		// Token: 0x0200010B RID: 267
		[ObfuscatedName("Parse.Core.Internal.ParseCloudCodeController/<>c__2`1")]
		[Serializable]
		public sealed class __c__2<T> : Object
		{
			// Token: 0x060009D5 RID: 2517 RVA: 0x00033E0C File Offset: 0x0003200C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__2()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCloudCodeController.__c__2<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCloudCodeController.__c__2<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009D6 RID: 2518 RVA: 0x00033E58 File Offset: 0x00032058
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024129, XrefRangeEnd = 1024154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _CallFunctionAsync_b__2_0(Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCloudCodeController.__c__2<T>.NativeMethodInfoPtr__CallFunctionAsync_b__2_0_Internal_T_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x060009D7 RID: 2519 RVA: 0x00033EBC File Offset: 0x000320BC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__2()
			{
				Il2CppClassPointerStore<ParseCloudCodeController.__c__2<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseCloudCodeController>.NativeClassPtr, "<>c__2`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCloudCodeController.__c__2<T>>.NativeClassPtr);
				ParseCloudCodeController.__c__2<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCloudCodeController.__c__2<T>>.NativeClassPtr, "<>9");
				ParseCloudCodeController.__c__2<T>.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCloudCodeController.__c__2<T>>.NativeClassPtr, "<>9__2_0");
				ParseCloudCodeController.__c__2<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCloudCodeController.__c__2<T>>.NativeClassPtr, 100664478);
				ParseCloudCodeController.__c__2<T>.NativeMethodInfoPtr__CallFunctionAsync_b__2_0_Internal_T_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCloudCodeController.__c__2<T>>.NativeClassPtr, 100664479);
			}

			// Token: 0x060009D8 RID: 2520 RVA: 0x00002409 File Offset: 0x00000609
			public __c__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002A0 RID: 672
			// (get) Token: 0x060009D9 RID: 2521 RVA: 0x00033F74 File Offset: 0x00032174
			// (set) Token: 0x060009DA RID: 2522 RVA: 0x00033F9F File Offset: 0x0003219F
			public unsafe static ParseCloudCodeController.__c__2<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseCloudCodeController.__c__2<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseCloudCodeController.__c__2<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseCloudCodeController.__c__2<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A1 RID: 673
			// (get) Token: 0x060009DB RID: 2523 RVA: 0x00033FB4 File Offset: 0x000321B4
			// (set) Token: 0x060009DC RID: 2524 RVA: 0x00033FDF File Offset: 0x000321DF
			public unsafe static Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, T> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseCloudCodeController.__c__2<T>.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseCloudCodeController.__c__2<T>.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006BB RID: 1723
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040006BC RID: 1724
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x040006BD RID: 1725
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006BE RID: 1726
			private static readonly IntPtr NativeMethodInfoPtr__CallFunctionAsync_b__2_0_Internal_T_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0;
		}

		// Token: 0x0200010C RID: 268
		private sealed class MethodInfoStoreGeneric_CallFunctionAsync_Public_Virtual_Final_New_Task_1_T_String_IDictionary_2_String_Object_String_CancellationToken_0<T>
		{
			// Token: 0x040006BF RID: 1727
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseCloudCodeController.NativeMethodInfoPtr_CallFunctionAsync_Public_Virtual_Final_New_Task_1_T_String_IDictionary_2_String_Object_String_CancellationToken_0, Il2CppClassPointerStore<ParseCloudCodeController>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
