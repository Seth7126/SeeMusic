using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading;

namespace Il2CppSystem.IO
{
	// Token: 0x020007A2 RID: 1954
	public class FileStreamAsyncResult : Object
	{
		// Token: 0x060061ED RID: 25069 RVA: 0x0021573C File Offset: 0x0021393C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374364, XrefRangeEnd = 1374380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileStreamAsyncResult(AsyncCallback cb, Object state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileStreamAsyncResult.NativeMethodInfoPtr__ctor_Public_Void_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061EE RID: 25070 RVA: 0x002157B8 File Offset: 0x002139B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374380, XrefRangeEnd = 1374383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CBWrapper(IAsyncResult ares)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileStreamAsyncResult.NativeMethodInfoPtr_CBWrapper_Private_Static_Void_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170018E4 RID: 6372
		// (get) Token: 0x060061EF RID: 25071 RVA: 0x00215804 File Offset: 0x00213A04
		public unsafe virtual Object AsyncState
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileStreamAsyncResult.NativeMethodInfoPtr_get_AsyncState_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x170018E5 RID: 6373
		// (get) Token: 0x060061F0 RID: 25072 RVA: 0x0021585C File Offset: 0x00213A5C
		public unsafe virtual bool CompletedSynchronously
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileStreamAsyncResult.NativeMethodInfoPtr_get_CompletedSynchronously_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170018E6 RID: 6374
		// (get) Token: 0x060061F1 RID: 25073 RVA: 0x002158AC File Offset: 0x00213AAC
		public unsafe virtual WaitHandle AsyncWaitHandle
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileStreamAsyncResult.NativeMethodInfoPtr_get_AsyncWaitHandle_Public_Virtual_Final_New_get_WaitHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WaitHandle>(intPtr3) : null;
			}
		}

		// Token: 0x170018E7 RID: 6375
		// (get) Token: 0x060061F2 RID: 25074 RVA: 0x00215904 File Offset: 0x00213B04
		public unsafe virtual bool IsCompleted
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileStreamAsyncResult.NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060061F3 RID: 25075 RVA: 0x00215954 File Offset: 0x00213B54
		// Note: this type is marked as 'beforefieldinit'.
		static FileStreamAsyncResult()
		{
			Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "FileStreamAsyncResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr);
			FileStreamAsyncResult.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, "state");
			FileStreamAsyncResult.NativeFieldInfoPtr_completed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, "completed");
			FileStreamAsyncResult.NativeFieldInfoPtr_wh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, "wh");
			FileStreamAsyncResult.NativeFieldInfoPtr_cb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, "cb");
			FileStreamAsyncResult.NativeFieldInfoPtr_completedSynch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, "completedSynch");
			FileStreamAsyncResult.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, "Count");
			FileStreamAsyncResult.NativeFieldInfoPtr_OriginalCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, "OriginalCount");
			FileStreamAsyncResult.NativeFieldInfoPtr_BytesRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, "BytesRead");
			FileStreamAsyncResult.NativeFieldInfoPtr_realcb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, "realcb");
			FileStreamAsyncResult.NativeMethodInfoPtr__ctor_Public_Void_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, 100676441);
			FileStreamAsyncResult.NativeMethodInfoPtr_CBWrapper_Private_Static_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, 100676442);
			FileStreamAsyncResult.NativeMethodInfoPtr_get_AsyncState_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, 100676443);
			FileStreamAsyncResult.NativeMethodInfoPtr_get_CompletedSynchronously_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, 100676444);
			FileStreamAsyncResult.NativeMethodInfoPtr_get_AsyncWaitHandle_Public_Virtual_Final_New_get_WaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, 100676445);
			FileStreamAsyncResult.NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileStreamAsyncResult>.NativeClassPtr, 100676446);
		}

		// Token: 0x060061F4 RID: 25076 RVA: 0x0000215C File Offset: 0x0000035C
		public FileStreamAsyncResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170018DB RID: 6363
		// (get) Token: 0x060061F5 RID: 25077 RVA: 0x00215AB0 File Offset: 0x00213CB0
		// (set) Token: 0x060061F6 RID: 25078 RVA: 0x00215AE4 File Offset: 0x00213CE4
		public unsafe Object state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_state);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_state), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170018DC RID: 6364
		// (get) Token: 0x060061F7 RID: 25079 RVA: 0x00215B0C File Offset: 0x00213D0C
		// (set) Token: 0x060061F8 RID: 25080 RVA: 0x00215B34 File Offset: 0x00213D34
		public unsafe bool completed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_completed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_completed)) = value;
			}
		}

		// Token: 0x170018DD RID: 6365
		// (get) Token: 0x060061F9 RID: 25081 RVA: 0x00215B58 File Offset: 0x00213D58
		// (set) Token: 0x060061FA RID: 25082 RVA: 0x00215B8C File Offset: 0x00213D8C
		public unsafe ManualResetEvent wh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_wh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_wh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170018DE RID: 6366
		// (get) Token: 0x060061FB RID: 25083 RVA: 0x00215BB4 File Offset: 0x00213DB4
		// (set) Token: 0x060061FC RID: 25084 RVA: 0x00215BE8 File Offset: 0x00213DE8
		public unsafe AsyncCallback cb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_cb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_cb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170018DF RID: 6367
		// (get) Token: 0x060061FD RID: 25085 RVA: 0x00215C10 File Offset: 0x00213E10
		// (set) Token: 0x060061FE RID: 25086 RVA: 0x00215C38 File Offset: 0x00213E38
		public unsafe bool completedSynch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_completedSynch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_completedSynch)) = value;
			}
		}

		// Token: 0x170018E0 RID: 6368
		// (get) Token: 0x060061FF RID: 25087 RVA: 0x00215C5C File Offset: 0x00213E5C
		// (set) Token: 0x06006200 RID: 25088 RVA: 0x00215C84 File Offset: 0x00213E84
		public unsafe int Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_Count)) = value;
			}
		}

		// Token: 0x170018E1 RID: 6369
		// (get) Token: 0x06006201 RID: 25089 RVA: 0x00215CA8 File Offset: 0x00213EA8
		// (set) Token: 0x06006202 RID: 25090 RVA: 0x00215CD0 File Offset: 0x00213ED0
		public unsafe int OriginalCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_OriginalCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_OriginalCount)) = value;
			}
		}

		// Token: 0x170018E2 RID: 6370
		// (get) Token: 0x06006203 RID: 25091 RVA: 0x00215CF4 File Offset: 0x00213EF4
		// (set) Token: 0x06006204 RID: 25092 RVA: 0x00215D1C File Offset: 0x00213F1C
		public unsafe int BytesRead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_BytesRead);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_BytesRead)) = value;
			}
		}

		// Token: 0x170018E3 RID: 6371
		// (get) Token: 0x06006205 RID: 25093 RVA: 0x00215D40 File Offset: 0x00213F40
		// (set) Token: 0x06006206 RID: 25094 RVA: 0x00215D74 File Offset: 0x00213F74
		public unsafe AsyncCallback realcb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_realcb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileStreamAsyncResult.NativeFieldInfoPtr_realcb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400514A RID: 20810
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x0400514B RID: 20811
		private static readonly IntPtr NativeFieldInfoPtr_completed;

		// Token: 0x0400514C RID: 20812
		private static readonly IntPtr NativeFieldInfoPtr_wh;

		// Token: 0x0400514D RID: 20813
		private static readonly IntPtr NativeFieldInfoPtr_cb;

		// Token: 0x0400514E RID: 20814
		private static readonly IntPtr NativeFieldInfoPtr_completedSynch;

		// Token: 0x0400514F RID: 20815
		private static readonly IntPtr NativeFieldInfoPtr_Count;

		// Token: 0x04005150 RID: 20816
		private static readonly IntPtr NativeFieldInfoPtr_OriginalCount;

		// Token: 0x04005151 RID: 20817
		private static readonly IntPtr NativeFieldInfoPtr_BytesRead;

		// Token: 0x04005152 RID: 20818
		private static readonly IntPtr NativeFieldInfoPtr_realcb;

		// Token: 0x04005153 RID: 20819
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AsyncCallback_Object_0;

		// Token: 0x04005154 RID: 20820
		private static readonly IntPtr NativeMethodInfoPtr_CBWrapper_Private_Static_Void_IAsyncResult_0;

		// Token: 0x04005155 RID: 20821
		private static readonly IntPtr NativeMethodInfoPtr_get_AsyncState_Public_Virtual_Final_New_get_Object_0;

		// Token: 0x04005156 RID: 20822
		private static readonly IntPtr NativeMethodInfoPtr_get_CompletedSynchronously_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04005157 RID: 20823
		private static readonly IntPtr NativeMethodInfoPtr_get_AsyncWaitHandle_Public_Virtual_Final_New_get_WaitHandle_0;

		// Token: 0x04005158 RID: 20824
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_Final_New_get_Boolean_0;
	}
}
