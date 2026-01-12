using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x0200010E RID: 270
	public sealed class PropertyExpression : MemberExpression
	{
		// Token: 0x060009B9 RID: 2489 RVA: 0x0003FAEC File Offset: 0x0003DCEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertyExpression(Expression expression, PropertyInfo member)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropertyExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyExpression.NativeMethodInfoPtr__ctor_Public_Void_Expression_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0003FB68 File Offset: 0x0003DD68
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override MemberInfo GetMember()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyExpression.NativeMethodInfoPtr_GetMember_Internal_Virtual_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr3) : null;
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x0003FBC0 File Offset: 0x0003DDC0
		public unsafe override Type Type
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859618, XrefRangeEnd = 859619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0003FC18 File Offset: 0x0003DE18
		// Note: this type is marked as 'beforefieldinit'.
		static PropertyExpression()
		{
			Il2CppClassPointerStore<PropertyExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "PropertyExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertyExpression>.NativeClassPtr);
			PropertyExpression.NativeFieldInfoPtr__property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyExpression>.NativeClassPtr, "_property");
			PropertyExpression.NativeMethodInfoPtr__ctor_Public_Void_Expression_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyExpression>.NativeClassPtr, 100664588);
			PropertyExpression.NativeMethodInfoPtr_GetMember_Internal_Virtual_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyExpression>.NativeClassPtr, 100664589);
			PropertyExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyExpression>.NativeClassPtr, 100664590);
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x0003FA84 File Offset: 0x0003DC84
		public PropertyExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0003FC98 File Offset: 0x0003DE98
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x0003FCCC File Offset: 0x0003DECC
		public unsafe PropertyInfo _property
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyExpression.NativeFieldInfoPtr__property);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyExpression.NativeFieldInfoPtr__property), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000746 RID: 1862
		private static readonly IntPtr NativeFieldInfoPtr__property;

		// Token: 0x04000747 RID: 1863
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expression_PropertyInfo_0;

		// Token: 0x04000748 RID: 1864
		private static readonly IntPtr NativeMethodInfoPtr_GetMember_Internal_Virtual_MemberInfo_0;

		// Token: 0x04000749 RID: 1865
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0;
	}
}
