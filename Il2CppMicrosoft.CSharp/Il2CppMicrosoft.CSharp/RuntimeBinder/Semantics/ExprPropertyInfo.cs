using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000AE RID: 174
	public sealed class ExprPropertyInfo : ExprWithType
	{
		// Token: 0x06000868 RID: 2152 RVA: 0x00031ED0 File Offset: 0x000300D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973530, RefRangeEnd = 973531, XrefRangeStart = 973520, XrefRangeEnd = 973530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprPropertyInfo(CType type, PropertySymbol propertySymbol, AggregateType propertyType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprPropertyInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propertySymbol);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propertyType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprPropertyInfo.NativeMethodInfoPtr__ctor_Public_Void_CType_PropertySymbol_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x00031F64 File Offset: 0x00030164
		public unsafe PropWithType Property
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprPropertyInfo.NativeMethodInfoPtr_get_Property_Public_get_PropWithType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropWithType>(intPtr3) : null;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x00031FBC File Offset: 0x000301BC
		public unsafe PropertyInfo PropertyInfo
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 973546, RefRangeEnd = 973547, XrefRangeStart = 973531, XrefRangeEnd = 973546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprPropertyInfo.NativeMethodInfoPtr_get_PropertyInfo_Public_get_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00032014 File Offset: 0x00030214
		// Note: this type is marked as 'beforefieldinit'.
		static ExprPropertyInfo()
		{
			Il2CppClassPointerStore<ExprPropertyInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprPropertyInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprPropertyInfo>.NativeClassPtr);
			ExprPropertyInfo.NativeFieldInfoPtr_field_Private_PropWithType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprPropertyInfo>.NativeClassPtr, "<Property>k__BackingField");
			ExprPropertyInfo.NativeMethodInfoPtr__ctor_Public_Void_CType_PropertySymbol_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprPropertyInfo>.NativeClassPtr, 100664431);
			ExprPropertyInfo.NativeMethodInfoPtr_get_Property_Public_get_PropWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprPropertyInfo>.NativeClassPtr, 100664432);
			ExprPropertyInfo.NativeMethodInfoPtr_get_PropertyInfo_Public_get_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprPropertyInfo>.NativeClassPtr, 100664433);
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprPropertyInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x00032094 File Offset: 0x00030294
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x000320C8 File Offset: 0x000302C8
		public unsafe PropWithType field_Private_PropWithType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprPropertyInfo.NativeFieldInfoPtr_field_Private_PropWithType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropWithType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprPropertyInfo.NativeFieldInfoPtr_field_Private_PropWithType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400091E RID: 2334
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PropWithType_0;

		// Token: 0x0400091F RID: 2335
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_PropertySymbol_AggregateType_0;

		// Token: 0x04000920 RID: 2336
		private static readonly IntPtr NativeMethodInfoPtr_get_Property_Public_get_PropWithType_0;

		// Token: 0x04000921 RID: 2337
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyInfo_Public_get_PropertyInfo_0;
	}
}
