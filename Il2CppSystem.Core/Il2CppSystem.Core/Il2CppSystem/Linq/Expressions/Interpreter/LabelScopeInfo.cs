using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001DA RID: 474
	public sealed class LabelScopeInfo : Object
	{
		// Token: 0x06001194 RID: 4500 RVA: 0x00063A2C File Offset: 0x00061C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864681, XrefRangeEnd = 864683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LabelScopeInfo(LabelScopeInfo parent, LabelScopeKind kind)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LabelScopeInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelScopeInfo.NativeMethodInfoPtr__ctor_Internal_Void_LabelScopeInfo_LabelScopeKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x00063AA4 File Offset: 0x00061CA4
		public unsafe bool CanJumpInto
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelScopeInfo.NativeMethodInfoPtr_get_CanJumpInto_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x00063AF4 File Offset: 0x00061CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864683, XrefRangeEnd = 864686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ContainsTarget(LabelTarget target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelScopeInfo.NativeMethodInfoPtr_ContainsTarget_Internal_Boolean_LabelTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x00063B5C File Offset: 0x00061D5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864686, XrefRangeEnd = 864690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetLabelInfo(LabelTarget target, out LabelInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LabelScopeInfo.NativeMethodInfoPtr_TryGetLabelInfo_Internal_Boolean_LabelTarget_byref_LabelInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			info = ((intPtr4 == 0) ? null : new LabelInfo(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x00063BF4 File Offset: 0x00061DF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864690, XrefRangeEnd = 864701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddLabelInfo(LabelTarget target, LabelInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelScopeInfo.NativeMethodInfoPtr_AddLabelInfo_Internal_Void_LabelTarget_LabelInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x00063C68 File Offset: 0x00061E68
		// Note: this type is marked as 'beforefieldinit'.
		static LabelScopeInfo()
		{
			Il2CppClassPointerStore<LabelScopeInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "LabelScopeInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LabelScopeInfo>.NativeClassPtr);
			LabelScopeInfo.NativeFieldInfoPtr__labels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LabelScopeInfo>.NativeClassPtr, "_labels");
			LabelScopeInfo.NativeFieldInfoPtr_Kind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LabelScopeInfo>.NativeClassPtr, "Kind");
			LabelScopeInfo.NativeFieldInfoPtr_Parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LabelScopeInfo>.NativeClassPtr, "Parent");
			LabelScopeInfo.NativeMethodInfoPtr__ctor_Internal_Void_LabelScopeInfo_LabelScopeKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelScopeInfo>.NativeClassPtr, 100665540);
			LabelScopeInfo.NativeMethodInfoPtr_get_CanJumpInto_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelScopeInfo>.NativeClassPtr, 100665541);
			LabelScopeInfo.NativeMethodInfoPtr_ContainsTarget_Internal_Boolean_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelScopeInfo>.NativeClassPtr, 100665542);
			LabelScopeInfo.NativeMethodInfoPtr_TryGetLabelInfo_Internal_Boolean_LabelTarget_byref_LabelInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelScopeInfo>.NativeClassPtr, 100665543);
			LabelScopeInfo.NativeMethodInfoPtr_AddLabelInfo_Internal_Void_LabelTarget_LabelInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelScopeInfo>.NativeClassPtr, 100665544);
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x00002075 File Offset: 0x00000275
		public LabelScopeInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x00063D38 File Offset: 0x00061F38
		// (set) Token: 0x0600119C RID: 4508 RVA: 0x00063D6C File Offset: 0x00061F6C
		public unsafe HybridReferenceDictionary<LabelTarget, LabelInfo> _labels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelScopeInfo.NativeFieldInfoPtr__labels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HybridReferenceDictionary<LabelTarget, LabelInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelScopeInfo.NativeFieldInfoPtr__labels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x00063D94 File Offset: 0x00061F94
		// (set) Token: 0x0600119E RID: 4510 RVA: 0x00063DBC File Offset: 0x00061FBC
		public unsafe LabelScopeKind Kind
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelScopeInfo.NativeFieldInfoPtr_Kind);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelScopeInfo.NativeFieldInfoPtr_Kind)) = value;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x0600119F RID: 4511 RVA: 0x00063DE0 File Offset: 0x00061FE0
		// (set) Token: 0x060011A0 RID: 4512 RVA: 0x00063E14 File Offset: 0x00062014
		public unsafe LabelScopeInfo Parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelScopeInfo.NativeFieldInfoPtr_Parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LabelScopeInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelScopeInfo.NativeFieldInfoPtr_Parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C50 RID: 3152
		private static readonly IntPtr NativeFieldInfoPtr__labels;

		// Token: 0x04000C51 RID: 3153
		private static readonly IntPtr NativeFieldInfoPtr_Kind;

		// Token: 0x04000C52 RID: 3154
		private static readonly IntPtr NativeFieldInfoPtr_Parent;

		// Token: 0x04000C53 RID: 3155
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_LabelScopeInfo_LabelScopeKind_0;

		// Token: 0x04000C54 RID: 3156
		private static readonly IntPtr NativeMethodInfoPtr_get_CanJumpInto_Internal_get_Boolean_0;

		// Token: 0x04000C55 RID: 3157
		private static readonly IntPtr NativeMethodInfoPtr_ContainsTarget_Internal_Boolean_LabelTarget_0;

		// Token: 0x04000C56 RID: 3158
		private static readonly IntPtr NativeMethodInfoPtr_TryGetLabelInfo_Internal_Boolean_LabelTarget_byref_LabelInfo_0;

		// Token: 0x04000C57 RID: 3159
		private static readonly IntPtr NativeMethodInfoPtr_AddLabelInfo_Internal_Void_LabelTarget_LabelInfo_0;
	}
}
