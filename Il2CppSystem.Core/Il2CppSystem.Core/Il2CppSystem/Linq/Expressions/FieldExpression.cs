using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x0200010D RID: 269
	public sealed class FieldExpression : MemberExpression
	{
		// Token: 0x060009B2 RID: 2482 RVA: 0x0003F8D8 File Offset: 0x0003DAD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859611, XrefRangeEnd = 859617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FieldExpression(Expression expression, FieldInfo member)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FieldExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldExpression.NativeMethodInfoPtr__ctor_Public_Void_Expression_FieldInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0003F954 File Offset: 0x0003DB54
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override MemberInfo GetMember()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldExpression.NativeMethodInfoPtr_GetMember_Internal_Virtual_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr3) : null;
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x0003F9AC File Offset: 0x0003DBAC
		public unsafe override Type Type
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859617, XrefRangeEnd = 859618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0003FA04 File Offset: 0x0003DC04
		// Note: this type is marked as 'beforefieldinit'.
		static FieldExpression()
		{
			Il2CppClassPointerStore<FieldExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "FieldExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FieldExpression>.NativeClassPtr);
			FieldExpression.NativeFieldInfoPtr__field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FieldExpression>.NativeClassPtr, "_field");
			FieldExpression.NativeMethodInfoPtr__ctor_Public_Void_Expression_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldExpression>.NativeClassPtr, 100664585);
			FieldExpression.NativeMethodInfoPtr_GetMember_Internal_Virtual_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldExpression>.NativeClassPtr, 100664586);
			FieldExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldExpression>.NativeClassPtr, 100664587);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0003FA84 File Offset: 0x0003DC84
		public FieldExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x0003FA90 File Offset: 0x0003DC90
		// (set) Token: 0x060009B8 RID: 2488 RVA: 0x0003FAC4 File Offset: 0x0003DCC4
		public unsafe FieldInfo _field
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldExpression.NativeFieldInfoPtr__field);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FieldInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldExpression.NativeFieldInfoPtr__field), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000742 RID: 1858
		private static readonly IntPtr NativeFieldInfoPtr__field;

		// Token: 0x04000743 RID: 1859
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expression_FieldInfo_0;

		// Token: 0x04000744 RID: 1860
		private static readonly IntPtr NativeMethodInfoPtr_GetMember_Internal_Virtual_MemberInfo_0;

		// Token: 0x04000745 RID: 1861
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0;
	}
}
