using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001EA RID: 490
	public sealed class ValidationState : Object
	{
		// Token: 0x0600259A RID: 9626 RVA: 0x000CC100 File Offset: 0x000CA300
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 540881, RefRangeEnd = 540884, XrefRangeStart = 540876, XrefRangeEnd = 540881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValidationState()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValidationState>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600259B RID: 9627 RVA: 0x000CC14C File Offset: 0x000CA34C
		// Note: this type is marked as 'beforefieldinit'.
		static ValidationState()
		{
			Il2CppClassPointerStore<ValidationState>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "ValidationState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValidationState>.NativeClassPtr);
			ValidationState.NativeFieldInfoPtr_IsNill = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "IsNill");
			ValidationState.NativeFieldInfoPtr_IsDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "IsDefault");
			ValidationState.NativeFieldInfoPtr_NeedValidateChildren = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "NeedValidateChildren");
			ValidationState.NativeFieldInfoPtr_CheckRequiredAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "CheckRequiredAttribute");
			ValidationState.NativeFieldInfoPtr_ValidationSkipped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "ValidationSkipped");
			ValidationState.NativeFieldInfoPtr_ProcessContents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "ProcessContents");
			ValidationState.NativeFieldInfoPtr_Validity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "Validity");
			ValidationState.NativeFieldInfoPtr_ElementDecl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "ElementDecl");
			ValidationState.NativeFieldInfoPtr_ElementDeclBeforeXsi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "ElementDeclBeforeXsi");
			ValidationState.NativeFieldInfoPtr_LocalName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "LocalName");
			ValidationState.NativeFieldInfoPtr_Namespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "Namespace");
			ValidationState.NativeFieldInfoPtr_Constr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "Constr");
			ValidationState.NativeFieldInfoPtr_CurrentState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "CurrentState");
			ValidationState.NativeFieldInfoPtr_HasMatched = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "HasMatched");
			ValidationState.NativeFieldInfoPtr_CurPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "CurPos");
			ValidationState.NativeFieldInfoPtr_AllElementsSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "AllElementsSet");
			ValidationState.NativeFieldInfoPtr_RunningPositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "RunningPositions");
			ValidationState.NativeFieldInfoPtr_TooComplex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, "TooComplex");
			ValidationState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationState>.NativeClassPtr, 100668312);
		}

		// Token: 0x0600259C RID: 9628 RVA: 0x000021EC File Offset: 0x000003EC
		public ValidationState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x000CC2F8 File Offset: 0x000CA4F8
		// (set) Token: 0x0600259E RID: 9630 RVA: 0x000CC320 File Offset: 0x000CA520
		public unsafe bool IsNill
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_IsNill);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_IsNill)) = value;
			}
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x0600259F RID: 9631 RVA: 0x000CC344 File Offset: 0x000CA544
		// (set) Token: 0x060025A0 RID: 9632 RVA: 0x000CC36C File Offset: 0x000CA56C
		public unsafe bool IsDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_IsDefault);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_IsDefault)) = value;
			}
		}

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x060025A1 RID: 9633 RVA: 0x000CC390 File Offset: 0x000CA590
		// (set) Token: 0x060025A2 RID: 9634 RVA: 0x000CC3B8 File Offset: 0x000CA5B8
		public unsafe bool NeedValidateChildren
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_NeedValidateChildren);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_NeedValidateChildren)) = value;
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x060025A3 RID: 9635 RVA: 0x000CC3DC File Offset: 0x000CA5DC
		// (set) Token: 0x060025A4 RID: 9636 RVA: 0x000CC404 File Offset: 0x000CA604
		public unsafe bool CheckRequiredAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_CheckRequiredAttribute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_CheckRequiredAttribute)) = value;
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x060025A5 RID: 9637 RVA: 0x000CC428 File Offset: 0x000CA628
		// (set) Token: 0x060025A6 RID: 9638 RVA: 0x000CC450 File Offset: 0x000CA650
		public unsafe bool ValidationSkipped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_ValidationSkipped);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_ValidationSkipped)) = value;
			}
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x060025A7 RID: 9639 RVA: 0x000CC474 File Offset: 0x000CA674
		// (set) Token: 0x060025A8 RID: 9640 RVA: 0x000CC49C File Offset: 0x000CA69C
		public unsafe XmlSchemaContentProcessing ProcessContents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_ProcessContents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_ProcessContents)) = value;
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x060025A9 RID: 9641 RVA: 0x000CC4C0 File Offset: 0x000CA6C0
		// (set) Token: 0x060025AA RID: 9642 RVA: 0x000CC4E8 File Offset: 0x000CA6E8
		public unsafe XmlSchemaValidity Validity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_Validity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_Validity)) = value;
			}
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x060025AB RID: 9643 RVA: 0x000CC50C File Offset: 0x000CA70C
		// (set) Token: 0x060025AC RID: 9644 RVA: 0x000CC540 File Offset: 0x000CA740
		public unsafe SchemaElementDecl ElementDecl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_ElementDecl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaElementDecl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_ElementDecl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x060025AD RID: 9645 RVA: 0x000CC568 File Offset: 0x000CA768
		// (set) Token: 0x060025AE RID: 9646 RVA: 0x000CC59C File Offset: 0x000CA79C
		public unsafe SchemaElementDecl ElementDeclBeforeXsi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_ElementDeclBeforeXsi);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaElementDecl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_ElementDeclBeforeXsi), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x060025AF RID: 9647 RVA: 0x000CC5C4 File Offset: 0x000CA7C4
		// (set) Token: 0x060025B0 RID: 9648 RVA: 0x000CC5ED File Offset: 0x000CA7ED
		public unsafe string LocalName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_LocalName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_LocalName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x060025B1 RID: 9649 RVA: 0x000CC614 File Offset: 0x000CA814
		// (set) Token: 0x060025B2 RID: 9650 RVA: 0x000CC63D File Offset: 0x000CA83D
		public unsafe string Namespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_Namespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_Namespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x060025B3 RID: 9651 RVA: 0x000CC664 File Offset: 0x000CA864
		// (set) Token: 0x060025B4 RID: 9652 RVA: 0x000CC698 File Offset: 0x000CA898
		public unsafe Il2CppReferenceArray<ConstraintStruct> Constr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_Constr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ConstraintStruct>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_Constr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x060025B5 RID: 9653 RVA: 0x000CC6C0 File Offset: 0x000CA8C0
		// (set) Token: 0x060025B6 RID: 9654 RVA: 0x000CC6E8 File Offset: 0x000CA8E8
		public unsafe StateUnion CurrentState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_CurrentState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_CurrentState)) = value;
			}
		}

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x060025B7 RID: 9655 RVA: 0x000CC70C File Offset: 0x000CA90C
		// (set) Token: 0x060025B8 RID: 9656 RVA: 0x000CC734 File Offset: 0x000CA934
		public unsafe bool HasMatched
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_HasMatched);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_HasMatched)) = value;
			}
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x060025B9 RID: 9657 RVA: 0x000CC758 File Offset: 0x000CA958
		// (set) Token: 0x060025BA RID: 9658 RVA: 0x000CC78C File Offset: 0x000CA98C
		public unsafe Il2CppReferenceArray<BitSet> CurPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_CurPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<BitSet>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_CurPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x060025BB RID: 9659 RVA: 0x000CC7B4 File Offset: 0x000CA9B4
		// (set) Token: 0x060025BC RID: 9660 RVA: 0x000CC7E8 File Offset: 0x000CA9E8
		public unsafe BitSet AllElementsSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_AllElementsSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BitSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_AllElementsSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x060025BD RID: 9661 RVA: 0x000CC810 File Offset: 0x000CAA10
		// (set) Token: 0x060025BE RID: 9662 RVA: 0x000CC844 File Offset: 0x000CAA44
		public unsafe List<RangePositionInfo> RunningPositions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_RunningPositions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RangePositionInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_RunningPositions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x060025BF RID: 9663 RVA: 0x000CC86C File Offset: 0x000CAA6C
		// (set) Token: 0x060025C0 RID: 9664 RVA: 0x000CC894 File Offset: 0x000CAA94
		public unsafe bool TooComplex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_TooComplex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationState.NativeFieldInfoPtr_TooComplex)) = value;
			}
		}

		// Token: 0x04001DBB RID: 7611
		private static readonly IntPtr NativeFieldInfoPtr_IsNill;

		// Token: 0x04001DBC RID: 7612
		private static readonly IntPtr NativeFieldInfoPtr_IsDefault;

		// Token: 0x04001DBD RID: 7613
		private static readonly IntPtr NativeFieldInfoPtr_NeedValidateChildren;

		// Token: 0x04001DBE RID: 7614
		private static readonly IntPtr NativeFieldInfoPtr_CheckRequiredAttribute;

		// Token: 0x04001DBF RID: 7615
		private static readonly IntPtr NativeFieldInfoPtr_ValidationSkipped;

		// Token: 0x04001DC0 RID: 7616
		private static readonly IntPtr NativeFieldInfoPtr_ProcessContents;

		// Token: 0x04001DC1 RID: 7617
		private static readonly IntPtr NativeFieldInfoPtr_Validity;

		// Token: 0x04001DC2 RID: 7618
		private static readonly IntPtr NativeFieldInfoPtr_ElementDecl;

		// Token: 0x04001DC3 RID: 7619
		private static readonly IntPtr NativeFieldInfoPtr_ElementDeclBeforeXsi;

		// Token: 0x04001DC4 RID: 7620
		private static readonly IntPtr NativeFieldInfoPtr_LocalName;

		// Token: 0x04001DC5 RID: 7621
		private static readonly IntPtr NativeFieldInfoPtr_Namespace;

		// Token: 0x04001DC6 RID: 7622
		private static readonly IntPtr NativeFieldInfoPtr_Constr;

		// Token: 0x04001DC7 RID: 7623
		private static readonly IntPtr NativeFieldInfoPtr_CurrentState;

		// Token: 0x04001DC8 RID: 7624
		private static readonly IntPtr NativeFieldInfoPtr_HasMatched;

		// Token: 0x04001DC9 RID: 7625
		private static readonly IntPtr NativeFieldInfoPtr_CurPos;

		// Token: 0x04001DCA RID: 7626
		private static readonly IntPtr NativeFieldInfoPtr_AllElementsSet;

		// Token: 0x04001DCB RID: 7627
		private static readonly IntPtr NativeFieldInfoPtr_RunningPositions;

		// Token: 0x04001DCC RID: 7628
		private static readonly IntPtr NativeFieldInfoPtr_TooComplex;

		// Token: 0x04001DCD RID: 7629
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
