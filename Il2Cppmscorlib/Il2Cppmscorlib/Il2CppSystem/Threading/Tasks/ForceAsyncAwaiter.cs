using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002C8 RID: 712
	public sealed class ForceAsyncAwaiter : ValueType
	{
		// Token: 0x060022D3 RID: 8915 RVA: 0x000C8FA4 File Offset: 0x000C71A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ForceAsyncAwaiter(Task task)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForceAsyncAwaiter.NativeMethodInfoPtr__ctor_Internal_Void_Task_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x000C900C File Offset: 0x000C720C
		[CallerCount(88)]
		[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ForceAsyncAwaiter GetAwaiter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForceAsyncAwaiter.NativeMethodInfoPtr_GetAwaiter_Public_ForceAsyncAwaiter_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ForceAsyncAwaiter(intPtr);
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x060022D5 RID: 8917 RVA: 0x000C905C File Offset: 0x000C725C
		public unsafe bool IsCompleted
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForceAsyncAwaiter.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x000C90B4 File Offset: 0x000C72B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1297300, RefRangeEnd = 1297302, XrefRangeStart = 1297298, XrefRangeEnd = 1297300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetResult()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForceAsyncAwaiter.NativeMethodInfoPtr_GetResult_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x000C90FC File Offset: 0x000C72FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297302, XrefRangeEnd = 1297304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnsafeOnCompleted(Action action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForceAsyncAwaiter.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x000C915C File Offset: 0x000C735C
		// Note: this type is marked as 'beforefieldinit'.
		static ForceAsyncAwaiter()
		{
			Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "ForceAsyncAwaiter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr);
			ForceAsyncAwaiter.NativeFieldInfoPtr__task = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr, "_task");
			ForceAsyncAwaiter.NativeMethodInfoPtr__ctor_Internal_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr, 100668438);
			ForceAsyncAwaiter.NativeMethodInfoPtr_GetAwaiter_Public_ForceAsyncAwaiter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr, 100668439);
			ForceAsyncAwaiter.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr, 100668440);
			ForceAsyncAwaiter.NativeMethodInfoPtr_GetResult_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr, 100668441);
			ForceAsyncAwaiter.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr, 100668442);
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ForceAsyncAwaiter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x000C9204 File Offset: 0x000C7404
		public ForceAsyncAwaiter()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr))
		{
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x060022DB RID: 8923 RVA: 0x000C9218 File Offset: 0x000C7418
		// (set) Token: 0x060022DC RID: 8924 RVA: 0x000C924C File Offset: 0x000C744C
		public unsafe Task _task
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForceAsyncAwaiter.NativeFieldInfoPtr__task);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForceAsyncAwaiter.NativeFieldInfoPtr__task), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400206E RID: 8302
		private static readonly IntPtr NativeFieldInfoPtr__task;

		// Token: 0x0400206F RID: 8303
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Task_0;

		// Token: 0x04002070 RID: 8304
		private static readonly IntPtr NativeMethodInfoPtr_GetAwaiter_Public_ForceAsyncAwaiter_0;

		// Token: 0x04002071 RID: 8305
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0;

		// Token: 0x04002072 RID: 8306
		private static readonly IntPtr NativeMethodInfoPtr_GetResult_Public_Void_0;

		// Token: 0x04002073 RID: 8307
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0;
	}
}
