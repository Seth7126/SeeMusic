using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x0200012E RID: 302
	public sealed class SwitchCase : Object
	{
		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x000484C4 File Offset: 0x000466C4
		public unsafe ReadOnlyCollection<Expression> TestValues
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchCase.NativeMethodInfoPtr_get_TestValues_Public_get_ReadOnlyCollection_1_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<Expression>>(intPtr3) : null;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x0004851C File Offset: 0x0004671C
		public unsafe Expression Body
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchCase.NativeMethodInfoPtr_get_Body_Public_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x00048574 File Offset: 0x00046774
		// Note: this type is marked as 'beforefieldinit'.
		static SwitchCase()
		{
			Il2CppClassPointerStore<SwitchCase>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "SwitchCase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SwitchCase>.NativeClassPtr);
			SwitchCase.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_Expression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchCase>.NativeClassPtr, "<TestValues>k__BackingField");
			SwitchCase.NativeFieldInfoPtr_field_Private_Expression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchCase>.NativeClassPtr, "<Body>k__BackingField");
			SwitchCase.NativeMethodInfoPtr_get_TestValues_Public_get_ReadOnlyCollection_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchCase>.NativeClassPtr, 100664844);
			SwitchCase.NativeMethodInfoPtr_get_Body_Public_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchCase>.NativeClassPtr, 100664845);
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00002075 File Offset: 0x00000275
		public SwitchCase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x000485F4 File Offset: 0x000467F4
		// (set) Token: 0x06000B4D RID: 2893 RVA: 0x00048628 File Offset: 0x00046828
		public unsafe ReadOnlyCollection<Expression> field_Private_ReadOnlyCollection_1_Expression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchCase.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_Expression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<Expression>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchCase.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_Expression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000B4E RID: 2894 RVA: 0x00048650 File Offset: 0x00046850
		// (set) Token: 0x06000B4F RID: 2895 RVA: 0x00048684 File Offset: 0x00046884
		public unsafe Expression field_Private_Expression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchCase.NativeFieldInfoPtr_field_Private_Expression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchCase.NativeFieldInfoPtr_field_Private_Expression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000870 RID: 2160
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_Expression_0;

		// Token: 0x04000871 RID: 2161
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expression_0;

		// Token: 0x04000872 RID: 2162
		private static readonly IntPtr NativeMethodInfoPtr_get_TestValues_Public_get_ReadOnlyCollection_1_Expression_0;

		// Token: 0x04000873 RID: 2163
		private static readonly IntPtr NativeMethodInfoPtr_get_Body_Public_get_Expression_0;
	}
}
