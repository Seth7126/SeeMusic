using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200027B RID: 635
	public sealed class StyleDataRef<T> : ValueType where T : new()
	{
		// Token: 0x06002236 RID: 8758 RVA: 0x000A1400 File Offset: 0x0009F600
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 660080, RefRangeEnd = 660092, XrefRangeStart = 660078, XrefRangeEnd = 660080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleDataRef<T> Acquire()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.NativeMethodInfoPtr_Acquire_Public_StyleDataRef_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new StyleDataRef<T>(intPtr);
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x000A1450 File Offset: 0x0009F650
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 660096, RefRangeEnd = 660102, XrefRangeStart = 660092, XrefRangeEnd = 660096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x000A1498 File Offset: 0x0009F698
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 660109, RefRangeEnd = 660110, XrefRangeStart = 660102, XrefRangeEnd = 660109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyFrom(StyleDataRef<T> other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.NativeMethodInfoPtr_CopyFrom_Public_Void_StyleDataRef_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x000A14FC File Offset: 0x0009F6FC
		[CallerCount(493)]
		[CachedScanResults(RefRangeStart = 660110, RefRangeEnd = 660603, XrefRangeStart = 660110, XrefRangeEnd = 660110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ref T Read()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.NativeMethodInfoPtr_Read_Public_byref_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr3) : null;
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x000A1558 File Offset: 0x0009F758
		[CallerCount(155)]
		[CachedScanResults(RefRangeStart = 660610, RefRangeEnd = 660765, XrefRangeStart = 660603, XrefRangeEnd = 660610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ref T Write()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.NativeMethodInfoPtr_Write_Public_byref_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr3) : null;
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x000A15B4 File Offset: 0x0009F7B4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 660771, RefRangeEnd = 660777, XrefRangeStart = 660765, XrefRangeEnd = 660771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StyleDataRef<T> Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.NativeMethodInfoPtr_Create_Public_Static_StyleDataRef_1_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new StyleDataRef<T>(intPtr);
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x000A15F0 File Offset: 0x0009F7F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 660779, RefRangeEnd = 660780, XrefRangeStart = 660777, XrefRangeEnd = 660779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x000A1648 File Offset: 0x0009F848
		[CallerCount(0)]
		public unsafe static bool operator ==(StyleDataRef<T> lhs, StyleDataRef<T> rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rhs));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleDataRef_1_T_StyleDataRef_1_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x000A16C4 File Offset: 0x0009F8C4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 660782, RefRangeEnd = 660787, XrefRangeStart = 660780, XrefRangeEnd = 660782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(StyleDataRef<T> other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleDataRef_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x000A1738 File Offset: 0x0009F938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660787, XrefRangeEnd = 660794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x000A17A4 File Offset: 0x0009F9A4
		// Note: this type is marked as 'beforefieldinit'.
		static StyleDataRef()
		{
			Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleDataRef`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr);
			StyleDataRef<T>.NativeFieldInfoPtr_m_Ref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr, "m_Ref");
			StyleDataRef<T>.NativeMethodInfoPtr_Acquire_Public_StyleDataRef_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr, 100667279);
			StyleDataRef<T>.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr, 100667280);
			StyleDataRef<T>.NativeMethodInfoPtr_CopyFrom_Public_Void_StyleDataRef_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr, 100667281);
			StyleDataRef<T>.NativeMethodInfoPtr_Read_Public_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr, 100667282);
			StyleDataRef<T>.NativeMethodInfoPtr_Write_Public_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr, 100667283);
			StyleDataRef<T>.NativeMethodInfoPtr_Create_Public_Static_StyleDataRef_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr, 100667284);
			StyleDataRef<T>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr, 100667285);
			StyleDataRef<T>.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleDataRef_1_T_StyleDataRef_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr, 100667286);
			StyleDataRef<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleDataRef_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr, 100667287);
			StyleDataRef<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr, 100667288);
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x0000679C File Offset: 0x0000499C
		public StyleDataRef(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x000A18EB File Offset: 0x0009FAEB
		public StyleDataRef()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr))
		{
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06002243 RID: 8771 RVA: 0x000A1900 File Offset: 0x0009FB00
		// (set) Token: 0x06002244 RID: 8772 RVA: 0x000A1934 File Offset: 0x0009FB34
		public unsafe StyleDataRef<T>.RefCounted m_Ref
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleDataRef<T>.NativeFieldInfoPtr_m_Ref);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleDataRef<T>.RefCounted>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleDataRef<T>.NativeFieldInfoPtr_m_Ref), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06002245 RID: 8773 RVA: 0x00003789 File Offset: 0x00001989
		public int refCount
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06002246 RID: 8774 RVA: 0x00003789 File Offset: 0x00001989
		public uint id
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0400178B RID: 6027
		private static readonly IntPtr NativeFieldInfoPtr_m_Ref;

		// Token: 0x0400178C RID: 6028
		private static readonly IntPtr NativeMethodInfoPtr_Acquire_Public_StyleDataRef_1_T_0;

		// Token: 0x0400178D RID: 6029
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

		// Token: 0x0400178E RID: 6030
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Void_StyleDataRef_1_T_0;

		// Token: 0x0400178F RID: 6031
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_byref_T_0;

		// Token: 0x04001790 RID: 6032
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_byref_T_0;

		// Token: 0x04001791 RID: 6033
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_StyleDataRef_1_T_0;

		// Token: 0x04001792 RID: 6034
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001793 RID: 6035
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleDataRef_1_T_StyleDataRef_1_T_0;

		// Token: 0x04001794 RID: 6036
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleDataRef_1_T_0;

		// Token: 0x04001795 RID: 6037
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0200027C RID: 636
		public class RefCounted : Object
		{
			// Token: 0x17000A91 RID: 2705
			// (get) Token: 0x06002247 RID: 8775 RVA: 0x000A195C File Offset: 0x0009FB5C
			public unsafe int refCount
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.RefCounted.NativeMethodInfoPtr_get_refCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002248 RID: 8776 RVA: 0x000A19AC File Offset: 0x0009FBAC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660069, XrefRangeEnd = 660074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RefCounted()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleDataRef<T>.RefCounted>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.RefCounted.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002249 RID: 8777 RVA: 0x000A19F8 File Offset: 0x0009FBF8
			[CallerCount(0)]
			public unsafe void Acquire()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.RefCounted.NativeMethodInfoPtr_Acquire_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600224A RID: 8778 RVA: 0x000A1A3C File Offset: 0x0009FC3C
			[CallerCount(0)]
			public unsafe void Release()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.RefCounted.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600224B RID: 8779 RVA: 0x000A1A80 File Offset: 0x0009FC80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660074, XrefRangeEnd = 660078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StyleDataRef<T>.RefCounted Copy()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleDataRef<T>.RefCounted.NativeMethodInfoPtr_Copy_Public_RefCounted_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StyleDataRef<T>.RefCounted>(intPtr3) : null;
			}

			// Token: 0x0600224C RID: 8780 RVA: 0x000A1AD8 File Offset: 0x0009FCD8
			// Note: this type is marked as 'beforefieldinit'.
			static RefCounted()
			{
				Il2CppClassPointerStore<StyleDataRef<T>.RefCounted>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StyleDataRef<T>>.NativeClassPtr, "RefCounted"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleDataRef<T>.RefCounted>.NativeClassPtr);
				StyleDataRef<T>.RefCounted.NativeFieldInfoPtr_m_NextId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleDataRef<T>.RefCounted>.NativeClassPtr, "m_NextId");
				StyleDataRef<T>.RefCounted.NativeFieldInfoPtr_m_RefCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleDataRef<T>.RefCounted>.NativeClassPtr, "m_RefCount");
				StyleDataRef<T>.RefCounted.NativeFieldInfoPtr_m_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleDataRef<T>.RefCounted>.NativeClassPtr, "m_Id");
				StyleDataRef<T>.RefCounted.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleDataRef<T>.RefCounted>.NativeClassPtr, "value");
				StyleDataRef<T>.RefCounted.NativeMethodInfoPtr_get_refCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>.RefCounted>.NativeClassPtr, 100667289);
				StyleDataRef<T>.RefCounted.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>.RefCounted>.NativeClassPtr, 100667290);
				StyleDataRef<T>.RefCounted.NativeMethodInfoPtr_Acquire_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>.RefCounted>.NativeClassPtr, 100667291);
				StyleDataRef<T>.RefCounted.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>.RefCounted>.NativeClassPtr, 100667292);
				StyleDataRef<T>.RefCounted.NativeMethodInfoPtr_Copy_Public_RefCounted_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleDataRef<T>.RefCounted>.NativeClassPtr, 100667293);
			}

			// Token: 0x0600224D RID: 8781 RVA: 0x000022B4 File Offset: 0x000004B4
			public RefCounted(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000A8D RID: 2701
			// (get) Token: 0x0600224E RID: 8782 RVA: 0x000A1BF4 File Offset: 0x0009FDF4
			// (set) Token: 0x0600224F RID: 8783 RVA: 0x000A1C12 File Offset: 0x0009FE12
			public unsafe static uint m_NextId
			{
				get
				{
					uint num;
					IL2CPP.il2cpp_field_static_get_value(StyleDataRef<T>.RefCounted.NativeFieldInfoPtr_m_NextId, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(StyleDataRef<T>.RefCounted.NativeFieldInfoPtr_m_NextId, (void*)(&value));
				}
			}

			// Token: 0x17000A8E RID: 2702
			// (get) Token: 0x06002250 RID: 8784 RVA: 0x000A1C24 File Offset: 0x0009FE24
			// (set) Token: 0x06002251 RID: 8785 RVA: 0x000A1C4C File Offset: 0x0009FE4C
			public unsafe int m_RefCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleDataRef<T>.RefCounted.NativeFieldInfoPtr_m_RefCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleDataRef<T>.RefCounted.NativeFieldInfoPtr_m_RefCount)) = value;
				}
			}

			// Token: 0x17000A8F RID: 2703
			// (get) Token: 0x06002252 RID: 8786 RVA: 0x000A1C70 File Offset: 0x0009FE70
			// (set) Token: 0x06002253 RID: 8787 RVA: 0x000A1C98 File Offset: 0x0009FE98
			public unsafe uint m_Id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleDataRef<T>.RefCounted.NativeFieldInfoPtr_m_Id);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleDataRef<T>.RefCounted.NativeFieldInfoPtr_m_Id)) = value;
				}
			}

			// Token: 0x17000A90 RID: 2704
			// (get) Token: 0x06002254 RID: 8788 RVA: 0x000A1CBC File Offset: 0x0009FEBC
			// (set) Token: 0x06002255 RID: 8789 RVA: 0x000A1CE8 File Offset: 0x0009FEE8
			public unsafe T value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleDataRef<T>.RefCounted.NativeFieldInfoPtr_value);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleDataRef<T>.RefCounted.NativeFieldInfoPtr_value);
					Type typeFromHandle = typeof(T);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x04001796 RID: 6038
			private static readonly IntPtr NativeFieldInfoPtr_m_NextId;

			// Token: 0x04001797 RID: 6039
			private static readonly IntPtr NativeFieldInfoPtr_m_RefCount;

			// Token: 0x04001798 RID: 6040
			private static readonly IntPtr NativeFieldInfoPtr_m_Id;

			// Token: 0x04001799 RID: 6041
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x0400179A RID: 6042
			private static readonly IntPtr NativeMethodInfoPtr_get_refCount_Public_get_Int32_0;

			// Token: 0x0400179B RID: 6043
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400179C RID: 6044
			private static readonly IntPtr NativeMethodInfoPtr_Acquire_Public_Void_0;

			// Token: 0x0400179D RID: 6045
			private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

			// Token: 0x0400179E RID: 6046
			private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_RefCounted_T_0;
		}
	}
}
