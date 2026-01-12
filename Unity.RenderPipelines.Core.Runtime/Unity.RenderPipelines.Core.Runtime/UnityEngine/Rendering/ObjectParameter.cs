using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;

namespace UnityEngine.Rendering
{
	// Token: 0x02000193 RID: 403
	[Serializable]
	public class ObjectParameter<T> : VolumeParameter<T>
	{
		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060012CF RID: 4815 RVA: 0x0005C2C0 File Offset: 0x0005A4C0
		// (set) Token: 0x060012D0 RID: 4816 RVA: 0x0005C318 File Offset: 0x0005A518
		public unsafe ReadOnlyCollection<VolumeParameter> parameters
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectParameter<T>.NativeMethodInfoPtr_get_parameters_Internal_get_ReadOnlyCollection_1_VolumeParameter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<VolumeParameter>>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectParameter<T>.NativeMethodInfoPtr_set_parameters_Private_set_Void_ReadOnlyCollection_1_VolumeParameter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060012D1 RID: 4817 RVA: 0x0005C374 File Offset: 0x0005A574
		// (set) Token: 0x060012D2 RID: 4818 RVA: 0x0005C3C4 File Offset: 0x0005A5C4
		public unsafe override bool overrideState
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectParameter<T>.NativeMethodInfoPtr_get_overrideState_Public_Virtual_Final_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectParameter<T>.NativeMethodInfoPtr_set_overrideState_Public_Virtual_Final_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x060012D3 RID: 4819 RVA: 0x0005C418 File Offset: 0x0005A618
		// (set) Token: 0x060012D4 RID: 4820 RVA: 0x0005C468 File Offset: 0x0005A668
		public unsafe override T value
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectParameter<T>.NativeMethodInfoPtr_get_value_Public_Virtual_Final_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939085, XrefRangeEnd = 939132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = value;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectParameter<T>.NativeMethodInfoPtr_set_value_Public_Virtual_Final_set_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x0005C500 File Offset: 0x0005A700
		[CallerCount(0)]
		public unsafe ObjectParameter(T value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectParameter<T>.NativeMethodInfoPtr__ctor_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0005C5A0 File Offset: 0x0005A7A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939132, XrefRangeEnd = 939154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Interp(VolumeParameter from, VolumeParameter to, float t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(from);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(to);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectParameter<T>.NativeMethodInfoPtr_Interp_Internal_Virtual_Void_VolumeParameter_VolumeParameter_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x0005C630 File Offset: 0x0005A830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939154, XrefRangeEnd = 939156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VolumeParameter _set_value_b__9_2(FieldInfo t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectParameter<T>.NativeMethodInfoPtr__set_value_b__9_2_Private_VolumeParameter_FieldInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VolumeParameter>(intPtr3) : null;
			}
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x0005C6A0 File Offset: 0x0005A8A0
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectParameter()
		{
			Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ObjectParameter`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr);
			ObjectParameter<T>.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_VolumeParameter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr, "<parameters>k__BackingField");
			ObjectParameter<T>.NativeMethodInfoPtr_get_parameters_Internal_get_ReadOnlyCollection_1_VolumeParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr, 100665332);
			ObjectParameter<T>.NativeMethodInfoPtr_set_parameters_Private_set_Void_ReadOnlyCollection_1_VolumeParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr, 100665333);
			ObjectParameter<T>.NativeMethodInfoPtr_get_overrideState_Public_Virtual_Final_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr, 100665334);
			ObjectParameter<T>.NativeMethodInfoPtr_set_overrideState_Public_Virtual_Final_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr, 100665335);
			ObjectParameter<T>.NativeMethodInfoPtr_get_value_Public_Virtual_Final_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr, 100665336);
			ObjectParameter<T>.NativeMethodInfoPtr_set_value_Public_Virtual_Final_set_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr, 100665337);
			ObjectParameter<T>.NativeMethodInfoPtr__ctor_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr, 100665338);
			ObjectParameter<T>.NativeMethodInfoPtr_Interp_Internal_Virtual_Void_VolumeParameter_VolumeParameter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr, 100665339);
			ObjectParameter<T>.NativeMethodInfoPtr__set_value_b__9_2_Private_VolumeParameter_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr, 100665340);
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x0005C7D3 File Offset: 0x0005A9D3
		public ObjectParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x0005C7DC File Offset: 0x0005A9DC
		// (set) Token: 0x060012DB RID: 4827 RVA: 0x0005C810 File Offset: 0x0005AA10
		public unsafe ReadOnlyCollection<VolumeParameter> field_Private_ReadOnlyCollection_1_VolumeParameter_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectParameter<T>.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_VolumeParameter_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<VolumeParameter>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectParameter<T>.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_VolumeParameter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000DB6 RID: 3510
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_VolumeParameter_0;

		// Token: 0x04000DB7 RID: 3511
		private static readonly IntPtr NativeMethodInfoPtr_get_parameters_Internal_get_ReadOnlyCollection_1_VolumeParameter_0;

		// Token: 0x04000DB8 RID: 3512
		private static readonly IntPtr NativeMethodInfoPtr_set_parameters_Private_set_Void_ReadOnlyCollection_1_VolumeParameter_0;

		// Token: 0x04000DB9 RID: 3513
		private static readonly IntPtr NativeMethodInfoPtr_get_overrideState_Public_Virtual_Final_get_Boolean_0;

		// Token: 0x04000DBA RID: 3514
		private static readonly IntPtr NativeMethodInfoPtr_set_overrideState_Public_Virtual_Final_set_Void_Boolean_0;

		// Token: 0x04000DBB RID: 3515
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_Final_get_T_0;

		// Token: 0x04000DBC RID: 3516
		private static readonly IntPtr NativeMethodInfoPtr_set_value_Public_Virtual_Final_set_Void_T_0;

		// Token: 0x04000DBD RID: 3517
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_T_0;

		// Token: 0x04000DBE RID: 3518
		private static readonly IntPtr NativeMethodInfoPtr_Interp_Internal_Virtual_Void_VolumeParameter_VolumeParameter_Single_0;

		// Token: 0x04000DBF RID: 3519
		private static readonly IntPtr NativeMethodInfoPtr__set_value_b__9_2_Private_VolumeParameter_FieldInfo_0;

		// Token: 0x02000194 RID: 404
		[ObfuscatedName("UnityEngine.Rendering.ObjectParameter`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique : Object
		{
			// Token: 0x060012DC RID: 4828 RVA: 0x0005C838 File Offset: 0x0005AA38
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012DD RID: 4829 RVA: 0x0005C884 File Offset: 0x0005AA84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939078, XrefRangeEnd = 939085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _set_value_b__9_0(FieldInfo t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeMethodInfoPtr__set_value_b__9_0_Internal_Boolean_FieldInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060012DE RID: 4830 RVA: 0x0005C8EC File Offset: 0x0005AAEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _set_value_b__9_1(FieldInfo t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeMethodInfoPtr__set_value_b__9_1_Internal_Int32_FieldInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060012DF RID: 4831 RVA: 0x0005C954 File Offset: 0x0005AB54
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique()
			{
				Il2CppClassPointerStore<ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObjectParameter<T>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique>.NativeClassPtr);
				ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique>.NativeClassPtr, "<>9");
				ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique>.NativeClassPtr, "<>9__9_0");
				ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique>.NativeClassPtr, "<>9__9_1");
				ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique>.NativeClassPtr, 100665342);
				ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeMethodInfoPtr__set_value_b__9_0_Internal_Boolean_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique>.NativeClassPtr, 100665343);
				ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeMethodInfoPtr__set_value_b__9_1_Internal_Int32_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique>.NativeClassPtr, 100665344);
			}

			// Token: 0x060012E0 RID: 4832 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700053C RID: 1340
			// (get) Token: 0x060012E1 RID: 4833 RVA: 0x0005CA34 File Offset: 0x0005AC34
			// (set) Token: 0x060012E2 RID: 4834 RVA: 0x0005CA5F File Offset: 0x0005AC5F
			public unsafe static ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700053D RID: 1341
			// (get) Token: 0x060012E3 RID: 4835 RVA: 0x0005CA74 File Offset: 0x0005AC74
			// (set) Token: 0x060012E4 RID: 4836 RVA: 0x0005CA9F File Offset: 0x0005AC9F
			public unsafe static Func<FieldInfo, bool> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FieldInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700053E RID: 1342
			// (get) Token: 0x060012E5 RID: 4837 RVA: 0x0005CAB4 File Offset: 0x0005ACB4
			// (set) Token: 0x060012E6 RID: 4838 RVA: 0x0005CADF File Offset: 0x0005ACDF
			public unsafe static Func<FieldInfo, int> __9__9_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FieldInfo, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ObjectParameter<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2FiBoInFu2FiUnique.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000DC0 RID: 3520
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000DC1 RID: 3521
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x04000DC2 RID: 3522
			private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

			// Token: 0x04000DC3 RID: 3523
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000DC4 RID: 3524
			private static readonly IntPtr NativeMethodInfoPtr__set_value_b__9_0_Internal_Boolean_FieldInfo_0;

			// Token: 0x04000DC5 RID: 3525
			private static readonly IntPtr NativeMethodInfoPtr__set_value_b__9_1_Internal_Int32_FieldInfo_0;
		}
	}
}
