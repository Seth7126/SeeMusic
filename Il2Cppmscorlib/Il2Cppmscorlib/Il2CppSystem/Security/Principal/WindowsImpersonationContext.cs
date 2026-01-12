using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Principal
{
	// Token: 0x020003F0 RID: 1008
	public class WindowsImpersonationContext : Object
	{
		// Token: 0x06003141 RID: 12609 RVA: 0x00114E98 File Offset: 0x00113098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316578, XrefRangeEnd = 1316584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsImpersonationContext.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003142 RID: 12610 RVA: 0x00114EDC File Offset: 0x001130DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316584, XrefRangeEnd = 1316601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Undo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsImpersonationContext.NativeMethodInfoPtr_Undo_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003143 RID: 12611 RVA: 0x00114F20 File Offset: 0x00113120
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1316602, RefRangeEnd = 1316603, XrefRangeStart = 1316601, XrefRangeEnd = 1316602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CloseToken(IntPtr token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsImpersonationContext.NativeMethodInfoPtr_CloseToken_Private_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003144 RID: 12612 RVA: 0x00114F74 File Offset: 0x00113174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316603, XrefRangeEnd = 1316604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr DuplicateToken(IntPtr token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsImpersonationContext.NativeMethodInfoPtr_DuplicateToken_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003145 RID: 12613 RVA: 0x00114FC8 File Offset: 0x001131C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316604, XrefRangeEnd = 1316605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetCurrentToken(IntPtr token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsImpersonationContext.NativeMethodInfoPtr_SetCurrentToken_Private_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003146 RID: 12614 RVA: 0x0011501C File Offset: 0x0011321C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316605, XrefRangeEnd = 1316606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RevertToSelf()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsImpersonationContext.NativeMethodInfoPtr_RevertToSelf_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003147 RID: 12615 RVA: 0x00115060 File Offset: 0x00113260
		// Note: this type is marked as 'beforefieldinit'.
		static WindowsImpersonationContext()
		{
			Il2CppClassPointerStore<WindowsImpersonationContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Principal", "WindowsImpersonationContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsImpersonationContext>.NativeClassPtr);
			WindowsImpersonationContext.NativeFieldInfoPtr__token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsImpersonationContext>.NativeClassPtr, "_token");
			WindowsImpersonationContext.NativeFieldInfoPtr_undo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsImpersonationContext>.NativeClassPtr, "undo");
			WindowsImpersonationContext.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsImpersonationContext>.NativeClassPtr, 100670247);
			WindowsImpersonationContext.NativeMethodInfoPtr_Undo_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsImpersonationContext>.NativeClassPtr, 100670248);
			WindowsImpersonationContext.NativeMethodInfoPtr_CloseToken_Private_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsImpersonationContext>.NativeClassPtr, 100670249);
			WindowsImpersonationContext.NativeMethodInfoPtr_DuplicateToken_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsImpersonationContext>.NativeClassPtr, 100670250);
			WindowsImpersonationContext.NativeMethodInfoPtr_SetCurrentToken_Private_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsImpersonationContext>.NativeClassPtr, 100670251);
			WindowsImpersonationContext.NativeMethodInfoPtr_RevertToSelf_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsImpersonationContext>.NativeClassPtr, 100670252);
		}

		// Token: 0x06003148 RID: 12616 RVA: 0x0000215C File Offset: 0x0000035C
		public WindowsImpersonationContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06003149 RID: 12617 RVA: 0x00115130 File Offset: 0x00113330
		// (set) Token: 0x0600314A RID: 12618 RVA: 0x00115158 File Offset: 0x00113358
		public unsafe IntPtr _token
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsImpersonationContext.NativeFieldInfoPtr__token);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsImpersonationContext.NativeFieldInfoPtr__token)) = value;
			}
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x0600314B RID: 12619 RVA: 0x0011517C File Offset: 0x0011337C
		// (set) Token: 0x0600314C RID: 12620 RVA: 0x001151A4 File Offset: 0x001133A4
		public unsafe bool undo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsImpersonationContext.NativeFieldInfoPtr_undo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsImpersonationContext.NativeFieldInfoPtr_undo)) = value;
			}
		}

		// Token: 0x04002B38 RID: 11064
		private static readonly IntPtr NativeFieldInfoPtr__token;

		// Token: 0x04002B39 RID: 11065
		private static readonly IntPtr NativeFieldInfoPtr_undo;

		// Token: 0x04002B3A RID: 11066
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04002B3B RID: 11067
		private static readonly IntPtr NativeMethodInfoPtr_Undo_Public_Void_0;

		// Token: 0x04002B3C RID: 11068
		private static readonly IntPtr NativeMethodInfoPtr_CloseToken_Private_Static_Boolean_IntPtr_0;

		// Token: 0x04002B3D RID: 11069
		private static readonly IntPtr NativeMethodInfoPtr_DuplicateToken_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x04002B3E RID: 11070
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentToken_Private_Static_Boolean_IntPtr_0;

		// Token: 0x04002B3F RID: 11071
		private static readonly IntPtr NativeMethodInfoPtr_RevertToSelf_Private_Static_Boolean_0;
	}
}
