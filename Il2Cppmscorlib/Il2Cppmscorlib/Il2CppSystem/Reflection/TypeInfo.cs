using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000618 RID: 1560
	public class TypeInfo : Type
	{
		// Token: 0x0600486F RID: 18543 RVA: 0x001871DC File Offset: 0x001853DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1341912, RefRangeEnd = 1341913, XrefRangeStart = 1341908, XrefRangeEnd = 1341912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeInfo.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004870 RID: 18544 RVA: 0x00187228 File Offset: 0x00185428
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual TypeInfo System_Reflection_IReflectableType_GetTypeInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeInfo.NativeMethodInfoPtr_System_Reflection_IReflectableType_GetTypeInfo_Private_Virtual_Final_New_TypeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeInfo>(intPtr3) : null;
		}

		// Token: 0x06004871 RID: 18545 RVA: 0x00187280 File Offset: 0x00185480
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Type AsType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeInfo.NativeMethodInfoPtr_AsType_Public_Virtual_New_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x06004872 RID: 18546 RVA: 0x001872E4 File Offset: 0x001854E4
		public unsafe virtual IEnumerable<ConstructorInfo> DeclaredConstructors
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeInfo.NativeMethodInfoPtr_get_DeclaredConstructors_Public_Virtual_New_get_IEnumerable_1_ConstructorInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ConstructorInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x06004873 RID: 18547 RVA: 0x00187348 File Offset: 0x00185548
		public unsafe virtual IEnumerable<FieldInfo> DeclaredFields
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeInfo.NativeMethodInfoPtr_get_DeclaredFields_Public_Virtual_New_get_IEnumerable_1_FieldInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<FieldInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x06004874 RID: 18548 RVA: 0x001873AC File Offset: 0x001855AC
		public unsafe virtual IEnumerable<MemberInfo> DeclaredMembers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeInfo.NativeMethodInfoPtr_get_DeclaredMembers_Public_Virtual_New_get_IEnumerable_1_MemberInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<MemberInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x06004875 RID: 18549 RVA: 0x00187410 File Offset: 0x00185610
		public unsafe virtual IEnumerable<PropertyInfo> DeclaredProperties
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeInfo.NativeMethodInfoPtr_get_DeclaredProperties_Public_Virtual_New_get_IEnumerable_1_PropertyInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<PropertyInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x06004876 RID: 18550 RVA: 0x00187474 File Offset: 0x00185674
		public unsafe virtual IEnumerable<Type> ImplementedInterfaces
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeInfo.NativeMethodInfoPtr_get_ImplementedInterfaces_Public_Virtual_New_get_IEnumerable_1_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Type>>(intPtr3) : null;
			}
		}

		// Token: 0x06004877 RID: 18551 RVA: 0x001874D8 File Offset: 0x001856D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341913, XrefRangeEnd = 1341923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsAssignableFrom(TypeInfo typeInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeInfo.NativeMethodInfoPtr_IsAssignableFrom_Public_Virtual_New_Boolean_TypeInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004878 RID: 18552 RVA: 0x0018754C File Offset: 0x0018574C
		// Note: this type is marked as 'beforefieldinit'.
		static TypeInfo()
		{
			Il2CppClassPointerStore<TypeInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "TypeInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeInfo>.NativeClassPtr);
			TypeInfo.NativeFieldInfoPtr_DeclaredOnlyLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeInfo>.NativeClassPtr, "DeclaredOnlyLookup");
			TypeInfo.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeInfo>.NativeClassPtr, 100672961);
			TypeInfo.NativeMethodInfoPtr_System_Reflection_IReflectableType_GetTypeInfo_Private_Virtual_Final_New_TypeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeInfo>.NativeClassPtr, 100672962);
			TypeInfo.NativeMethodInfoPtr_AsType_Public_Virtual_New_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeInfo>.NativeClassPtr, 100672963);
			TypeInfo.NativeMethodInfoPtr_get_DeclaredConstructors_Public_Virtual_New_get_IEnumerable_1_ConstructorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeInfo>.NativeClassPtr, 100672964);
			TypeInfo.NativeMethodInfoPtr_get_DeclaredFields_Public_Virtual_New_get_IEnumerable_1_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeInfo>.NativeClassPtr, 100672965);
			TypeInfo.NativeMethodInfoPtr_get_DeclaredMembers_Public_Virtual_New_get_IEnumerable_1_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeInfo>.NativeClassPtr, 100672966);
			TypeInfo.NativeMethodInfoPtr_get_DeclaredProperties_Public_Virtual_New_get_IEnumerable_1_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeInfo>.NativeClassPtr, 100672967);
			TypeInfo.NativeMethodInfoPtr_get_ImplementedInterfaces_Public_Virtual_New_get_IEnumerable_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeInfo>.NativeClassPtr, 100672968);
			TypeInfo.NativeMethodInfoPtr_IsAssignableFrom_Public_Virtual_New_Boolean_TypeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeInfo>.NativeClassPtr, 100672969);
		}

		// Token: 0x06004879 RID: 18553 RVA: 0x00184EBC File Offset: 0x001830BC
		public TypeInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x0600487A RID: 18554 RVA: 0x00187644 File Offset: 0x00185844
		// (set) Token: 0x0600487B RID: 18555 RVA: 0x00187662 File Offset: 0x00185862
		public unsafe static BindingFlags DeclaredOnlyLookup
		{
			get
			{
				BindingFlags bindingFlags;
				IL2CPP.il2cpp_field_static_get_value(TypeInfo.NativeFieldInfoPtr_DeclaredOnlyLookup, (void*)(&bindingFlags));
				return bindingFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeInfo.NativeFieldInfoPtr_DeclaredOnlyLookup, (void*)(&value));
			}
		}

		// Token: 0x04003CAE RID: 15534
		private static readonly IntPtr NativeFieldInfoPtr_DeclaredOnlyLookup;

		// Token: 0x04003CAF RID: 15535
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04003CB0 RID: 15536
		private static readonly IntPtr NativeMethodInfoPtr_System_Reflection_IReflectableType_GetTypeInfo_Private_Virtual_Final_New_TypeInfo_0;

		// Token: 0x04003CB1 RID: 15537
		private static readonly IntPtr NativeMethodInfoPtr_AsType_Public_Virtual_New_Type_0;

		// Token: 0x04003CB2 RID: 15538
		private static readonly IntPtr NativeMethodInfoPtr_get_DeclaredConstructors_Public_Virtual_New_get_IEnumerable_1_ConstructorInfo_0;

		// Token: 0x04003CB3 RID: 15539
		private static readonly IntPtr NativeMethodInfoPtr_get_DeclaredFields_Public_Virtual_New_get_IEnumerable_1_FieldInfo_0;

		// Token: 0x04003CB4 RID: 15540
		private static readonly IntPtr NativeMethodInfoPtr_get_DeclaredMembers_Public_Virtual_New_get_IEnumerable_1_MemberInfo_0;

		// Token: 0x04003CB5 RID: 15541
		private static readonly IntPtr NativeMethodInfoPtr_get_DeclaredProperties_Public_Virtual_New_get_IEnumerable_1_PropertyInfo_0;

		// Token: 0x04003CB6 RID: 15542
		private static readonly IntPtr NativeMethodInfoPtr_get_ImplementedInterfaces_Public_Virtual_New_get_IEnumerable_1_Type_0;

		// Token: 0x04003CB7 RID: 15543
		private static readonly IntPtr NativeMethodInfoPtr_IsAssignableFrom_Public_Virtual_New_Boolean_TypeInfo_0;
	}
}
