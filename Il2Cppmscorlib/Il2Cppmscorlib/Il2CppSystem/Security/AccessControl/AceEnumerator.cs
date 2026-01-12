using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x020003F9 RID: 1017
	public sealed class AceEnumerator : Object
	{
		// Token: 0x060031C2 RID: 12738 RVA: 0x00117684 File Offset: 0x00115884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AceEnumerator(GenericAcl owner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AceEnumerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AceEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_GenericAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x060031C3 RID: 12739 RVA: 0x001176E8 File Offset: 0x001158E8
		public unsafe GenericAce Current
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AceEnumerator.NativeMethodInfoPtr_get_Current_Public_get_GenericAce_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericAce>(intPtr3) : null;
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x060031C4 RID: 12740 RVA: 0x00117740 File Offset: 0x00115940
		public unsafe Object System.Collections.IEnumerator.Current
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AceEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060031C5 RID: 12741 RVA: 0x00117798 File Offset: 0x00115998
		[CallerCount(0)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AceEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031C6 RID: 12742 RVA: 0x001177E8 File Offset: 0x001159E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505479, RefRangeEnd = 505481, XrefRangeStart = 505479, XrefRangeEnd = 505481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AceEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031C7 RID: 12743 RVA: 0x0011782C File Offset: 0x00115A2C
		// Note: this type is marked as 'beforefieldinit'.
		static AceEnumerator()
		{
			Il2CppClassPointerStore<AceEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "AceEnumerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AceEnumerator>.NativeClassPtr);
			AceEnumerator.NativeFieldInfoPtr_owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AceEnumerator>.NativeClassPtr, "owner");
			AceEnumerator.NativeFieldInfoPtr_current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AceEnumerator>.NativeClassPtr, "current");
			AceEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_GenericAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AceEnumerator>.NativeClassPtr, 100670300);
			AceEnumerator.NativeMethodInfoPtr_get_Current_Public_get_GenericAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AceEnumerator>.NativeClassPtr, 100670301);
			AceEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AceEnumerator>.NativeClassPtr, 100670302);
			AceEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AceEnumerator>.NativeClassPtr, 100670303);
			AceEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AceEnumerator>.NativeClassPtr, 100670304);
		}

		// Token: 0x060031C8 RID: 12744 RVA: 0x0000215C File Offset: 0x0000035C
		public AceEnumerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x060031C9 RID: 12745 RVA: 0x001178E8 File Offset: 0x00115AE8
		// (set) Token: 0x060031CA RID: 12746 RVA: 0x0011791C File Offset: 0x00115B1C
		public unsafe GenericAcl owner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AceEnumerator.NativeFieldInfoPtr_owner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GenericAcl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AceEnumerator.NativeFieldInfoPtr_owner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x060031CB RID: 12747 RVA: 0x00117944 File Offset: 0x00115B44
		// (set) Token: 0x060031CC RID: 12748 RVA: 0x0011796C File Offset: 0x00115B6C
		public unsafe int current
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AceEnumerator.NativeFieldInfoPtr_current);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AceEnumerator.NativeFieldInfoPtr_current)) = value;
			}
		}

		// Token: 0x04002B9E RID: 11166
		private static readonly IntPtr NativeFieldInfoPtr_owner;

		// Token: 0x04002B9F RID: 11167
		private static readonly IntPtr NativeFieldInfoPtr_current;

		// Token: 0x04002BA0 RID: 11168
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_GenericAcl_0;

		// Token: 0x04002BA1 RID: 11169
		private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_get_GenericAce_0;

		// Token: 0x04002BA2 RID: 11170
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04002BA3 RID: 11171
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04002BA4 RID: 11172
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;
	}
}
