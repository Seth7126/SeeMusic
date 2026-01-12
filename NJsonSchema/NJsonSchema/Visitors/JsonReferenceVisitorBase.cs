using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;
using Namotion.Reflection;
using Newtonsoft.Json.Serialization;
using NJsonSchema.References;

namespace NJsonSchema.Visitors
{
	// Token: 0x02000025 RID: 37
	public class JsonReferenceVisitorBase : Object
	{
		// Token: 0x060001C8 RID: 456 RVA: 0x0000AABC File Offset: 0x00008CBC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonReferenceVisitorBase(IContractResolver contractResolver)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contractResolver);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.NativeMethodInfoPtr__ctor_Protected_Void_IContractResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000AB20 File Offset: 0x00008D20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072561, XrefRangeEnd = 1072584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Visit(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReferenceVisitorBase.NativeMethodInfoPtr_Visit_Public_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000AB84 File Offset: 0x00008D84
		[CallerCount(0)]
		public unsafe virtual IJsonReference VisitJsonReference(IJsonReference reference, string path, string typeNameHint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reference);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeNameHint);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReferenceVisitorBase.NativeMethodInfoPtr_VisitJsonReference_Protected_Abstract_Virtual_New_IJsonReference_IJsonReference_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IJsonReference>(intPtr3) : null;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000AC2C File Offset: 0x00008E2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072584, XrefRangeEnd = 1072682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Visit(Object obj, string path, string typeNameHint, ISet<Object> checkedObjects, Action<Object> replacer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeNameHint);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(checkedObjects);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(replacer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReferenceVisitorBase.NativeMethodInfoPtr_Visit_Protected_Virtual_New_Void_Object_String_String_ISet_1_Object_Action_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000ACF0 File Offset: 0x00008EF0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1072682, RefRangeEnd = 1072686, XrefRangeStart = 1072682, XrefRangeEnd = 1072682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReplaceOrDelete<T>(ObservableCollection<T> collection, int index, T obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = obj;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref obj;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.MethodInfoStoreGeneric_ReplaceOrDelete_Private_Static_Void_ObservableCollection_1_T_Int32_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000ADA4 File Offset: 0x00008FA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072686, XrefRangeEnd = 1072691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReplaceOrDelete(IList collection, int index, Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.NativeMethodInfoPtr_ReplaceOrDelete_Private_Static_Void_IList_Int32_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000AE1C File Offset: 0x0000901C
		// Note: this type is marked as 'beforefieldinit'.
		static JsonReferenceVisitorBase()
		{
			Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Visitors", "JsonReferenceVisitorBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr);
			JsonReferenceVisitorBase.NativeFieldInfoPtr__contractResolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "_contractResolver");
			JsonReferenceVisitorBase.NativeMethodInfoPtr__ctor_Protected_Void_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, 100663510);
			JsonReferenceVisitorBase.NativeMethodInfoPtr_Visit_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, 100663511);
			JsonReferenceVisitorBase.NativeMethodInfoPtr_VisitJsonReference_Protected_Abstract_Virtual_New_IJsonReference_IJsonReference_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, 100663512);
			JsonReferenceVisitorBase.NativeMethodInfoPtr_Visit_Protected_Virtual_New_Void_Object_String_String_ISet_1_Object_Action_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, 100663513);
			JsonReferenceVisitorBase.NativeMethodInfoPtr_ReplaceOrDelete_Private_Static_Void_ObservableCollection_1_T_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, 100663514);
			JsonReferenceVisitorBase.NativeMethodInfoPtr_ReplaceOrDelete_Private_Static_Void_IList_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, 100663515);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00002344 File Offset: 0x00000544
		public JsonReferenceVisitorBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000AED8 File Offset: 0x000090D8
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x0000AF0C File Offset: 0x0000910C
		public unsafe IContractResolver _contractResolver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.NativeFieldInfoPtr__contractResolver);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IContractResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.NativeFieldInfoPtr__contractResolver), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeFieldInfoPtr__contractResolver;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IContractResolver_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_Visit_Public_Virtual_New_Void_Object_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_VisitJsonReference_Protected_Abstract_Virtual_New_IJsonReference_IJsonReference_String_String_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_Visit_Protected_Virtual_New_Void_Object_String_String_ISet_1_Object_Action_1_Object_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceOrDelete_Private_Static_Void_ObservableCollection_1_T_Int32_T_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceOrDelete_Private_Static_Void_IList_Int32_Object_0;

		// Token: 0x02000026 RID: 38
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique : Object
		{
			// Token: 0x060001D2 RID: 466 RVA: 0x0000AF34 File Offset: 0x00009134
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001D3 RID: 467 RVA: 0x0000AF80 File Offset: 0x00009180
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072440, XrefRangeEnd = 1072447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__3_0(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeMethodInfoPtr__Visit_b__3_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001D4 RID: 468 RVA: 0x0000AFDC File Offset: 0x000091DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072447, XrefRangeEnd = 1072454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__5_20(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeMethodInfoPtr__Visit_b__5_20_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001D5 RID: 469 RVA: 0x0000B038 File Offset: 0x00009238
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr, "<>9");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr, "<>9__3_0");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9__5_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr, "<>9__5_20");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr, 100663517);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeMethodInfoPtr__Visit_b__3_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr, 100663518);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeMethodInfoPtr__Visit_b__5_20_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr, 100663519);
			}

			// Token: 0x060001D6 RID: 470 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000B0DC File Offset: 0x000092DC
			// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000B107 File Offset: 0x00009307
			public unsafe static JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000B11C File Offset: 0x0000931C
			// (set) Token: 0x060001DA RID: 474 RVA: 0x0000B147 File Offset: 0x00009347
			public unsafe static Action<Object> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x060001DB RID: 475 RVA: 0x0000B15C File Offset: 0x0000935C
			// (set) Token: 0x060001DC RID: 476 RVA: 0x0000B187 File Offset: 0x00009387
			public unsafe static Action<Object> __9__5_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9__5_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9__5_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400014E RID: 334
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400014F RID: 335
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04000150 RID: 336
			private static readonly IntPtr NativeFieldInfoPtr___9__5_20;

			// Token: 0x04000151 RID: 337
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000152 RID: 338
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__3_0_Internal_Void_Object_0;

			// Token: 0x04000153 RID: 339
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__5_20_Internal_Void_Object_0;
		}

		// Token: 0x02000027 RID: 39
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique : Object
		{
			// Token: 0x060001DD RID: 477 RVA: 0x0000B19C File Offset: 0x0000939C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001DE RID: 478 RVA: 0x0000B1E8 File Offset: 0x000093E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072454, XrefRangeEnd = 1072458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__0(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001DF RID: 479 RVA: 0x0000B244 File Offset: 0x00009444
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072458, XrefRangeEnd = 1072461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__1(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__1_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E0 RID: 480 RVA: 0x0000B2A0 File Offset: 0x000094A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072461, XrefRangeEnd = 1072464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__2(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__2_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E1 RID: 481 RVA: 0x0000B2FC File Offset: 0x000094FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072464, XrefRangeEnd = 1072469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__3(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__3_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E2 RID: 482 RVA: 0x0000B358 File Offset: 0x00009558
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072469, XrefRangeEnd = 1072472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__4(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__4_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E3 RID: 483 RVA: 0x0000B3B4 File Offset: 0x000095B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072472, XrefRangeEnd = 1072475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__5(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__5_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E4 RID: 484 RVA: 0x0000B410 File Offset: 0x00009610
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072475, XrefRangeEnd = 1072483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__6(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__6_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E5 RID: 485 RVA: 0x0000B46C File Offset: 0x0000966C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072483, XrefRangeEnd = 1072490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _Visit_b__14(JsonProperty p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__14_Internal_Boolean_JsonProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001E6 RID: 486 RVA: 0x0000B4D4 File Offset: 0x000096D4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeFieldInfoPtr_schema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr, "schema");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeFieldInfoPtr_obj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr, "obj");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeFieldInfoPtr___9__14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr, "<>9__14");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr, 100663520);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr, 100663521);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__1_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr, 100663522);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__2_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr, 100663523);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__3_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr, 100663524);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__4_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr, 100663525);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__5_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr, 100663526);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__6_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr, 100663527);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeMethodInfoPtr__Visit_b__14_Internal_Boolean_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>.NativeClassPtr, 100663528);
			}

			// Token: 0x060001E7 RID: 487 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000B5F0 File Offset: 0x000097F0
			// (set) Token: 0x060001E9 RID: 489 RVA: 0x0000B624 File Offset: 0x00009824
			public unsafe JsonSchema schema
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeFieldInfoPtr_schema);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeFieldInfoPtr_schema), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x060001EA RID: 490 RVA: 0x0000B64C File Offset: 0x0000984C
			// (set) Token: 0x060001EB RID: 491 RVA: 0x0000B680 File Offset: 0x00009880
			public unsafe Object obj
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeFieldInfoPtr_obj);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeFieldInfoPtr_obj), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x060001EC RID: 492 RVA: 0x0000B6A8 File Offset: 0x000098A8
			// (set) Token: 0x060001ED RID: 493 RVA: 0x0000B6DC File Offset: 0x000098DC
			public unsafe Func<JsonProperty, bool> __9__14
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeFieldInfoPtr___9__14);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonProperty, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique.NativeFieldInfoPtr___9__14), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000154 RID: 340
			private static readonly IntPtr NativeFieldInfoPtr_schema;

			// Token: 0x04000155 RID: 341
			private static readonly IntPtr NativeFieldInfoPtr_obj;

			// Token: 0x04000156 RID: 342
			private static readonly IntPtr NativeFieldInfoPtr___9__14;

			// Token: 0x04000157 RID: 343
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000158 RID: 344
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__0_Internal_Void_Object_0;

			// Token: 0x04000159 RID: 345
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__1_Internal_Void_Object_0;

			// Token: 0x0400015A RID: 346
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__2_Internal_Void_Object_0;

			// Token: 0x0400015B RID: 347
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__3_Internal_Void_Object_0;

			// Token: 0x0400015C RID: 348
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__4_Internal_Void_Object_0;

			// Token: 0x0400015D RID: 349
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__5_Internal_Void_Object_0;

			// Token: 0x0400015E RID: 350
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__6_Internal_Void_Object_0;

			// Token: 0x0400015F RID: 351
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__14_Internal_Boolean_JsonProperty_0;
		}

		// Token: 0x02000028 RID: 40
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique : Object
		{
			// Token: 0x060001EE RID: 494 RVA: 0x0000B704 File Offset: 0x00009904
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001EF RID: 495 RVA: 0x0000B750 File Offset: 0x00009950
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_items = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>.NativeClassPtr, "items");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_allOf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>.NativeClassPtr, "allOf");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_anyOf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>.NativeClassPtr, "anyOf");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_oneOf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>.NativeClassPtr, "oneOf");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>.NativeClassPtr, "CS$<>8__locals1");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>.NativeClassPtr, 100663529);
			}

			// Token: 0x060001F0 RID: 496 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000B7F4 File Offset: 0x000099F4
			// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000B828 File Offset: 0x00009A28
			public unsafe ObservableCollection<JsonSchema> items
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_items);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableCollection<JsonSchema>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_items), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000B850 File Offset: 0x00009A50
			// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000B884 File Offset: 0x00009A84
			public unsafe ObservableCollection<JsonSchema> allOf
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_allOf);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableCollection<JsonSchema>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_allOf), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000B8AC File Offset: 0x00009AAC
			// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000B8E0 File Offset: 0x00009AE0
			public unsafe ObservableCollection<JsonSchema> anyOf
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_anyOf);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableCollection<JsonSchema>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_anyOf), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000B908 File Offset: 0x00009B08
			// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000B93C File Offset: 0x00009B3C
			public unsafe ObservableCollection<JsonSchema> oneOf
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_oneOf);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableCollection<JsonSchema>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_oneOf), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000B964 File Offset: 0x00009B64
			// (set) Token: 0x060001FA RID: 506 RVA: 0x0000B998 File Offset: 0x00009B98
			public unsafe JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000160 RID: 352
			private static readonly IntPtr NativeFieldInfoPtr_items;

			// Token: 0x04000161 RID: 353
			private static readonly IntPtr NativeFieldInfoPtr_allOf;

			// Token: 0x04000162 RID: 354
			private static readonly IntPtr NativeFieldInfoPtr_anyOf;

			// Token: 0x04000163 RID: 355
			private static readonly IntPtr NativeFieldInfoPtr_oneOf;

			// Token: 0x04000164 RID: 356
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0;

			// Token: 0x04000165 RID: 357
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000029 RID: 41
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_10")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique : Object
		{
			// Token: 0x060001FB RID: 507 RVA: 0x0000B9C0 File Offset: 0x00009BC0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001FC RID: 508 RVA: 0x0000BA0C File Offset: 0x00009C0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072490, XrefRangeEnd = 1072497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _Visit_b__17(ContextualPropertyInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeMethodInfoPtr__Visit_b__17_Internal_Boolean_ContextualPropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001FD RID: 509 RVA: 0x0000BA74 File Offset: 0x00009C74
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_10");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeFieldInfoPtr_dictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique>.NativeClassPtr, "dictionary");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeFieldInfoPtr_contextualType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique>.NativeClassPtr, "contextualType");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique>.NativeClassPtr, "CS$<>8__locals10");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeFieldInfoPtr___9__17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique>.NativeClassPtr, "<>9__17");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique>.NativeClassPtr, 100663530);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeMethodInfoPtr__Visit_b__17_Internal_Boolean_ContextualPropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique>.NativeClassPtr, 100663531);
			}

			// Token: 0x060001FE RID: 510 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x060001FF RID: 511 RVA: 0x0000BB18 File Offset: 0x00009D18
			// (set) Token: 0x06000200 RID: 512 RVA: 0x0000BB4C File Offset: 0x00009D4C
			public unsafe IDictionary dictionary
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeFieldInfoPtr_dictionary);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeFieldInfoPtr_dictionary), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x06000201 RID: 513 RVA: 0x0000BB74 File Offset: 0x00009D74
			// (set) Token: 0x06000202 RID: 514 RVA: 0x0000BBA8 File Offset: 0x00009DA8
			public unsafe ContextualType contextualType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeFieldInfoPtr_contextualType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeFieldInfoPtr_contextualType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x06000203 RID: 515 RVA: 0x0000BBD0 File Offset: 0x00009DD0
			// (set) Token: 0x06000204 RID: 516 RVA: 0x0000BC04 File Offset: 0x00009E04
			public unsafe JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x06000205 RID: 517 RVA: 0x0000BC2C File Offset: 0x00009E2C
			// (set) Token: 0x06000206 RID: 518 RVA: 0x0000BC60 File Offset: 0x00009E60
			public unsafe Func<ContextualPropertyInfo, bool> __9__17
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeFieldInfoPtr___9__17);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ContextualPropertyInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique.NativeFieldInfoPtr___9__17), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000166 RID: 358
			private static readonly IntPtr NativeFieldInfoPtr_dictionary;

			// Token: 0x04000167 RID: 359
			private static readonly IntPtr NativeFieldInfoPtr_contextualType;

			// Token: 0x04000168 RID: 360
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0;

			// Token: 0x04000169 RID: 361
			private static readonly IntPtr NativeFieldInfoPtr___9__17;

			// Token: 0x0400016A RID: 362
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400016B RID: 363
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__17_Internal_Boolean_ContextualPropertyInfo_0;
		}

		// Token: 0x0200002A RID: 42
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_11")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObkeObUnique : Object
		{
			// Token: 0x06000207 RID: 519 RVA: 0x0000BC88 File Offset: 0x00009E88
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObkeObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000208 RID: 520 RVA: 0x0000BCD4 File Offset: 0x00009ED4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072497, XrefRangeEnd = 1072504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__16(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique.NativeMethodInfoPtr__Visit_b__16_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000209 RID: 521 RVA: 0x0000BD30 File Offset: 0x00009F30
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObkeObUnique()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_11");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique>.NativeClassPtr, "key");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique>.NativeClassPtr, "CS$<>8__locals11");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique>.NativeClassPtr, 100663532);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique.NativeMethodInfoPtr__Visit_b__16_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique>.NativeClassPtr, 100663533);
			}

			// Token: 0x0600020A RID: 522 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedObkeObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x0600020B RID: 523 RVA: 0x0000BDAC File Offset: 0x00009FAC
			// (set) Token: 0x0600020C RID: 524 RVA: 0x0000BDE0 File Offset: 0x00009FE0
			public unsafe Object key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique.NativeFieldInfoPtr_key);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique.NativeFieldInfoPtr_key), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x0600020D RID: 525 RVA: 0x0000BE08 File Offset: 0x0000A008
			// (set) Token: 0x0600020E RID: 526 RVA: 0x0000BE3C File Offset: 0x0000A03C
			public unsafe JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique field_Public_ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedObkeObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400016C RID: 364
			private static readonly IntPtr NativeFieldInfoPtr_key;

			// Token: 0x0400016D RID: 365
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique_0;

			// Token: 0x0400016E RID: 366
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400016F RID: 367
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__16_Internal_Void_Object_0;
		}

		// Token: 0x0200002B RID: 43
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_12")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedCoprObUnique : Object
		{
			// Token: 0x0600020F RID: 527 RVA: 0x0000BE64 File Offset: 0x0000A064
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedCoprObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000210 RID: 528 RVA: 0x0000BEB0 File Offset: 0x0000A0B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072504, XrefRangeEnd = 1072505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__18(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique.NativeMethodInfoPtr__Visit_b__18_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000211 RID: 529 RVA: 0x0000BF0C File Offset: 0x0000A10C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedCoprObUnique()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_12");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique.NativeFieldInfoPtr_property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique>.NativeClassPtr, "property");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique>.NativeClassPtr, "CS$<>8__locals12");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique>.NativeClassPtr, 100663534);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique.NativeMethodInfoPtr__Visit_b__18_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique>.NativeClassPtr, 100663535);
			}

			// Token: 0x06000212 RID: 530 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedCoprObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x06000213 RID: 531 RVA: 0x0000BF88 File Offset: 0x0000A188
			// (set) Token: 0x06000214 RID: 532 RVA: 0x0000BFBC File Offset: 0x0000A1BC
			public unsafe ContextualPropertyInfo property
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique.NativeFieldInfoPtr_property);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualPropertyInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique.NativeFieldInfoPtr_property), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x06000215 RID: 533 RVA: 0x0000BFE4 File Offset: 0x0000A1E4
			// (set) Token: 0x06000216 RID: 534 RVA: 0x0000C018 File Offset: 0x0000A218
			public unsafe JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique field_Public_ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedCoprObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000170 RID: 368
			private static readonly IntPtr NativeFieldInfoPtr_property;

			// Token: 0x04000171 RID: 369
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIDdiCocoObFu2BoCoUnique_0;

			// Token: 0x04000172 RID: 370
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000173 RID: 371
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__18_Internal_Void_Object_0;
		}

		// Token: 0x0200002C RID: 44
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_13")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedILliUnique : Object
		{
			// Token: 0x06000217 RID: 535 RVA: 0x0000C040 File Offset: 0x0000A240
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedILliUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedILliUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedILliUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000218 RID: 536 RVA: 0x0000C08C File Offset: 0x0000A28C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedILliUnique()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedILliUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_13");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedILliUnique>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedILliUnique.NativeFieldInfoPtr_list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedILliUnique>.NativeClassPtr, "list");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedILliUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedILliUnique>.NativeClassPtr, 100663536);
			}

			// Token: 0x06000219 RID: 537 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedILliUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x0600021A RID: 538 RVA: 0x0000C0E0 File Offset: 0x0000A2E0
			// (set) Token: 0x0600021B RID: 539 RVA: 0x0000C114 File Offset: 0x0000A314
			public unsafe IList list
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedILliUnique.NativeFieldInfoPtr_list);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedILliUnique.NativeFieldInfoPtr_list), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000174 RID: 372
			private static readonly IntPtr NativeFieldInfoPtr_list;

			// Token: 0x04000175 RID: 373
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200002D RID: 45
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_14")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique : Object
		{
			// Token: 0x0600021C RID: 540 RVA: 0x0000C13C File Offset: 0x0000A33C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600021D RID: 541 RVA: 0x0000C188 File Offset: 0x0000A388
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072505, XrefRangeEnd = 1072510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__19(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique.NativeMethodInfoPtr__Visit_b__19_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600021E RID: 542 RVA: 0x0000C1E4 File Offset: 0x0000A3E4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_14");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique>.NativeClassPtr, "index");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedILliUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique>.NativeClassPtr, "CS$<>8__locals13");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique>.NativeClassPtr, 100663537);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique.NativeMethodInfoPtr__Visit_b__19_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique>.NativeClassPtr, 100663538);
			}

			// Token: 0x0600021F RID: 543 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x06000220 RID: 544 RVA: 0x0000C260 File Offset: 0x0000A460
			// (set) Token: 0x06000221 RID: 545 RVA: 0x0000C288 File Offset: 0x0000A488
			public unsafe int index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique.NativeFieldInfoPtr_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique.NativeFieldInfoPtr_index)) = value;
				}
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x06000222 RID: 546 RVA: 0x0000C2AC File Offset: 0x0000A4AC
			// (set) Token: 0x06000223 RID: 547 RVA: 0x0000C2E0 File Offset: 0x0000A4E0
			public unsafe JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedILliUnique field_Public_ObjectCompilerGeneratedNPrivateSealedILliUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedILliUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedILliUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin42VooVoObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedILliUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000176 RID: 374
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x04000177 RID: 375
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedILliUnique_0;

			// Token: 0x04000178 RID: 376
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000179 RID: 377
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__19_Internal_Void_Object_0;
		}

		// Token: 0x0200002E RID: 46
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_2")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0 : Object
		{
			// Token: 0x06000224 RID: 548 RVA: 0x0000C308 File Offset: 0x0000A508
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000225 RID: 549 RVA: 0x0000C354 File Offset: 0x0000A554
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072510, XrefRangeEnd = 1072517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__7(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0.NativeMethodInfoPtr__Visit_b__7_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000226 RID: 550 RVA: 0x0000C3B0 File Offset: 0x0000A5B0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0>.NativeClassPtr, "index");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0>.NativeClassPtr, "CS$<>8__locals2");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0>.NativeClassPtr, 100663539);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0.NativeMethodInfoPtr__Visit_b__7_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0>.NativeClassPtr, 100663540);
			}

			// Token: 0x06000227 RID: 551 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x06000228 RID: 552 RVA: 0x0000C42C File Offset: 0x0000A62C
			// (set) Token: 0x06000229 RID: 553 RVA: 0x0000C454 File Offset: 0x0000A654
			public unsafe int index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0.NativeFieldInfoPtr_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0.NativeFieldInfoPtr_index)) = value;
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x0600022A RID: 554 RVA: 0x0000C478 File Offset: 0x0000A678
			// (set) Token: 0x0600022B RID: 555 RVA: 0x0000C4AC File Offset: 0x0000A6AC
			public unsafe JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb0.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400017A RID: 378
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x0400017B RID: 379
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0;

			// Token: 0x0400017C RID: 380
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400017D RID: 381
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__7_Internal_Void_Object_0;
		}

		// Token: 0x0200002F RID: 47
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_3")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1 : Object
		{
			// Token: 0x0600022C RID: 556 RVA: 0x0000C4D4 File Offset: 0x0000A6D4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600022D RID: 557 RVA: 0x0000C520 File Offset: 0x0000A720
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072517, XrefRangeEnd = 1072524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__8(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1.NativeMethodInfoPtr__Visit_b__8_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600022E RID: 558 RVA: 0x0000C57C File Offset: 0x0000A77C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_3");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1>.NativeClassPtr, "index");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1>.NativeClassPtr, "CS$<>8__locals3");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1>.NativeClassPtr, 100663541);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1.NativeMethodInfoPtr__Visit_b__8_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1>.NativeClassPtr, 100663542);
			}

			// Token: 0x0600022F RID: 559 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x06000230 RID: 560 RVA: 0x0000C5F8 File Offset: 0x0000A7F8
			// (set) Token: 0x06000231 RID: 561 RVA: 0x0000C620 File Offset: 0x0000A820
			public unsafe int index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1.NativeFieldInfoPtr_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1.NativeFieldInfoPtr_index)) = value;
				}
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x06000232 RID: 562 RVA: 0x0000C644 File Offset: 0x0000A844
			// (set) Token: 0x06000233 RID: 563 RVA: 0x0000C678 File Offset: 0x0000A878
			public unsafe JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb1.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400017E RID: 382
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x0400017F RID: 383
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0;

			// Token: 0x04000180 RID: 384
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000181 RID: 385
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__8_Internal_Void_Object_0;
		}

		// Token: 0x02000030 RID: 48
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_4")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2 : Object
		{
			// Token: 0x06000234 RID: 564 RVA: 0x0000C6A0 File Offset: 0x0000A8A0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000235 RID: 565 RVA: 0x0000C6EC File Offset: 0x0000A8EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072524, XrefRangeEnd = 1072531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__9(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2.NativeMethodInfoPtr__Visit_b__9_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000236 RID: 566 RVA: 0x0000C748 File Offset: 0x0000A948
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_4");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2>.NativeClassPtr, "index");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2>.NativeClassPtr, "CS$<>8__locals4");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2>.NativeClassPtr, 100663543);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2.NativeMethodInfoPtr__Visit_b__9_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2>.NativeClassPtr, 100663544);
			}

			// Token: 0x06000237 RID: 567 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x06000238 RID: 568 RVA: 0x0000C7C4 File Offset: 0x0000A9C4
			// (set) Token: 0x06000239 RID: 569 RVA: 0x0000C7EC File Offset: 0x0000A9EC
			public unsafe int index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2.NativeFieldInfoPtr_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2.NativeFieldInfoPtr_index)) = value;
				}
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x0600023A RID: 570 RVA: 0x0000C810 File Offset: 0x0000AA10
			// (set) Token: 0x0600023B RID: 571 RVA: 0x0000C844 File Offset: 0x0000AA44
			public unsafe JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb2.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000182 RID: 386
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x04000183 RID: 387
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0;

			// Token: 0x04000184 RID: 388
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000185 RID: 389
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__9_Internal_Void_Object_0;
		}

		// Token: 0x02000031 RID: 49
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_5")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3 : Object
		{
			// Token: 0x0600023C RID: 572 RVA: 0x0000C86C File Offset: 0x0000AA6C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600023D RID: 573 RVA: 0x0000C8B8 File Offset: 0x0000AAB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072531, XrefRangeEnd = 1072538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__10(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3.NativeMethodInfoPtr__Visit_b__10_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600023E RID: 574 RVA: 0x0000C914 File Offset: 0x0000AB14
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_5");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3>.NativeClassPtr, "index");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3>.NativeClassPtr, "CS$<>8__locals5");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3>.NativeClassPtr, 100663545);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3.NativeMethodInfoPtr__Visit_b__10_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3>.NativeClassPtr, 100663546);
			}

			// Token: 0x0600023F RID: 575 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x06000240 RID: 576 RVA: 0x0000C990 File Offset: 0x0000AB90
			// (set) Token: 0x06000241 RID: 577 RVA: 0x0000C9B8 File Offset: 0x0000ABB8
			public unsafe int index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3.NativeFieldInfoPtr_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3.NativeFieldInfoPtr_index)) = value;
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x06000242 RID: 578 RVA: 0x0000C9DC File Offset: 0x0000ABDC
			// (set) Token: 0x06000243 RID: 579 RVA: 0x0000CA10 File Offset: 0x0000AC10
			public unsafe JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedInin16VooVoOb3.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000186 RID: 390
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x04000187 RID: 391
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0;

			// Token: 0x04000188 RID: 392
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000189 RID: 393
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__10_Internal_Void_Object_0;
		}

		// Token: 0x02000032 RID: 50
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_6")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0 : Object
		{
			// Token: 0x06000244 RID: 580 RVA: 0x0000CA38 File Offset: 0x0000AC38
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000245 RID: 581 RVA: 0x0000CA84 File Offset: 0x0000AC84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072538, XrefRangeEnd = 1072544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__11(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0.NativeMethodInfoPtr__Visit_b__11_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000246 RID: 582 RVA: 0x0000CAE0 File Offset: 0x0000ACE0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_6");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0.NativeFieldInfoPtr_p = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0>.NativeClassPtr, "p");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0>.NativeClassPtr, "CS$<>8__locals6");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0>.NativeClassPtr, 100663547);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0.NativeMethodInfoPtr__Visit_b__11_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0>.NativeClassPtr, 100663548);
			}

			// Token: 0x06000247 RID: 583 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x06000248 RID: 584 RVA: 0x0000CB5C File Offset: 0x0000AD5C
			// (set) Token: 0x06000249 RID: 585 RVA: 0x0000CB90 File Offset: 0x0000AD90
			public unsafe KeyValuePair<string, JsonSchemaProperty> p
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0.NativeFieldInfoPtr_p);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyValuePair<string, JsonSchemaProperty>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0.NativeFieldInfoPtr_p), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x0600024A RID: 586 RVA: 0x0000CBB8 File Offset: 0x0000ADB8
			// (set) Token: 0x0600024B RID: 587 RVA: 0x0000CBEC File Offset: 0x0000ADEC
			public unsafe JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb0.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400018A RID: 394
			private static readonly IntPtr NativeFieldInfoPtr_p;

			// Token: 0x0400018B RID: 395
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0;

			// Token: 0x0400018C RID: 396
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400018D RID: 397
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__11_Internal_Void_Object_0;
		}

		// Token: 0x02000033 RID: 51
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_7")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1 : Object
		{
			// Token: 0x0600024C RID: 588 RVA: 0x0000CC14 File Offset: 0x0000AE14
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600024D RID: 589 RVA: 0x0000CC60 File Offset: 0x0000AE60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072544, XrefRangeEnd = 1072550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__12(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1.NativeMethodInfoPtr__Visit_b__12_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600024E RID: 590 RVA: 0x0000CCBC File Offset: 0x0000AEBC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_7");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1.NativeFieldInfoPtr_p = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1>.NativeClassPtr, "p");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1>.NativeClassPtr, "CS$<>8__locals7");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1>.NativeClassPtr, 100663549);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1.NativeMethodInfoPtr__Visit_b__12_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1>.NativeClassPtr, 100663550);
			}

			// Token: 0x0600024F RID: 591 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x06000250 RID: 592 RVA: 0x0000CD38 File Offset: 0x0000AF38
			// (set) Token: 0x06000251 RID: 593 RVA: 0x0000CD6C File Offset: 0x0000AF6C
			public unsafe KeyValuePair<string, JsonSchemaProperty> p
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1.NativeFieldInfoPtr_p);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyValuePair<string, JsonSchemaProperty>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1.NativeFieldInfoPtr_p), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x06000252 RID: 594 RVA: 0x0000CD94 File Offset: 0x0000AF94
			// (set) Token: 0x06000253 RID: 595 RVA: 0x0000CDC8 File Offset: 0x0000AFC8
			public unsafe JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb1.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400018E RID: 398
			private static readonly IntPtr NativeFieldInfoPtr_p;

			// Token: 0x0400018F RID: 399
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0;

			// Token: 0x04000190 RID: 400
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000191 RID: 401
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__12_Internal_Void_Object_0;
		}

		// Token: 0x02000034 RID: 52
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_8")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2 : Object
		{
			// Token: 0x06000254 RID: 596 RVA: 0x0000CDF0 File Offset: 0x0000AFF0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000255 RID: 597 RVA: 0x0000CE3C File Offset: 0x0000B03C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072550, XrefRangeEnd = 1072558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__13(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2.NativeMethodInfoPtr__Visit_b__13_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000256 RID: 598 RVA: 0x0000CE98 File Offset: 0x0000B098
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_8");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2.NativeFieldInfoPtr_p = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2>.NativeClassPtr, "p");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2>.NativeClassPtr, "CS$<>8__locals8");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2>.NativeClassPtr, 100663551);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2.NativeMethodInfoPtr__Visit_b__13_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2>.NativeClassPtr, 100663552);
			}

			// Token: 0x06000257 RID: 599 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x06000258 RID: 600 RVA: 0x0000CF14 File Offset: 0x0000B114
			// (set) Token: 0x06000259 RID: 601 RVA: 0x0000CF48 File Offset: 0x0000B148
			public unsafe KeyValuePair<string, JsonSchema> p
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2.NativeFieldInfoPtr_p);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyValuePair<string, JsonSchema>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2.NativeFieldInfoPtr_p), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x0600025A RID: 602 RVA: 0x0000CF70 File Offset: 0x0000B170
			// (set) Token: 0x0600025B RID: 603 RVA: 0x0000CFA4 File Offset: 0x0000B1A4
			public unsafe JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedKe2StJsp16VooVoOb2.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000192 RID: 402
			private static readonly IntPtr NativeFieldInfoPtr_p;

			// Token: 0x04000193 RID: 403
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedOb1JsitalOb1JsanonUnique_0;

			// Token: 0x04000194 RID: 404
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000195 RID: 405
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__13_Internal_Void_Object_0;
		}

		// Token: 0x02000035 RID: 53
		[ObfuscatedName("NJsonSchema.Visitors.JsonReferenceVisitorBase/<>c__DisplayClass5_9")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedJsprObUnique : Object
		{
			// Token: 0x0600025C RID: 604 RVA: 0x0000CFCC File Offset: 0x0000B1CC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedJsprObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600025D RID: 605 RVA: 0x0000D018 File Offset: 0x0000B218
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072558, XrefRangeEnd = 1072561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Visit_b__15(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique.NativeMethodInfoPtr__Visit_b__15_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600025E RID: 606 RVA: 0x0000D074 File Offset: 0x0000B274
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedJsprObUnique()
			{
				Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr, "<>c__DisplayClass5_9");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique>.NativeClassPtr);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique.NativeFieldInfoPtr_property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique>.NativeClassPtr, "property");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique>.NativeClassPtr, "CS$<>8__locals9");
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique>.NativeClassPtr, 100663553);
				JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique.NativeMethodInfoPtr__Visit_b__15_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique>.NativeClassPtr, 100663554);
			}

			// Token: 0x0600025F RID: 607 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedJsprObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x06000260 RID: 608 RVA: 0x0000D0F0 File Offset: 0x0000B2F0
			// (set) Token: 0x06000261 RID: 609 RVA: 0x0000D124 File Offset: 0x0000B324
			public unsafe JsonProperty property
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique.NativeFieldInfoPtr_property);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique.NativeFieldInfoPtr_property), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x06000262 RID: 610 RVA: 0x0000D14C File Offset: 0x0000B34C
			// (set) Token: 0x06000263 RID: 611 RVA: 0x0000D180 File Offset: 0x0000B380
			public unsafe JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceVisitorBase.ObjectCompilerGeneratedNPrivateSealedJsprObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000196 RID: 406
			private static readonly IntPtr NativeFieldInfoPtr_property;

			// Token: 0x04000197 RID: 407
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedJsscObobFu2BoJsUnique_0;

			// Token: 0x04000198 RID: 408
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000199 RID: 409
			private static readonly IntPtr NativeMethodInfoPtr__Visit_b__15_Internal_Void_Object_0;
		}

		// Token: 0x02000036 RID: 54
		private sealed class MethodInfoStoreGeneric_ReplaceOrDelete_Private_Static_Void_ObservableCollection_1_T_Int32_T_0<T>
		{
			// Token: 0x0400019A RID: 410
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonReferenceVisitorBase.NativeMethodInfoPtr_ReplaceOrDelete_Private_Static_Void_ObservableCollection_1_T_Int32_T_0, Il2CppClassPointerStore<JsonReferenceVisitorBase>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
