using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using NatML.API.Graph;
using NatML.API.Services;

namespace NatML.API
{
	// Token: 0x0200003B RID: 59
	public sealed class NatMLClient : Object
	{
		// Token: 0x060002DB RID: 731 RVA: 0x0000FCEC File Offset: 0x0000DEEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122402, XrefRangeEnd = 1122412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NatMLClient(string accessKey = null, string url = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NatMLClient>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(accessKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatMLClient.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000FD68 File Offset: 0x0000DF68
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1122445, RefRangeEnd = 1122448, XrefRangeStart = 1122412, XrefRangeEnd = 1122445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NatMLClient(IGraphClient client)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NatMLClient>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(client);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatMLClient.NativeMethodInfoPtr__ctor_Public_Void_IGraphClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000FDCC File Offset: 0x0000DFCC
		// Note: this type is marked as 'beforefieldinit'.
		static NatMLClient()
		{
			Il2CppClassPointerStore<NatMLClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API", "NatMLClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NatMLClient>.NativeClassPtr);
			NatMLClient.NativeFieldInfoPtr_field_Public_Static_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatMLClient>.NativeClassPtr, "URL");
			NatMLClient.NativeFieldInfoPtr_Users = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatMLClient>.NativeClassPtr, "Users");
			NatMLClient.NativeFieldInfoPtr_Predictors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatMLClient>.NativeClassPtr, "Predictors");
			NatMLClient.NativeFieldInfoPtr_Graphs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatMLClient>.NativeClassPtr, "Graphs");
			NatMLClient.NativeFieldInfoPtr_Storage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatMLClient>.NativeClassPtr, "Storage");
			NatMLClient.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatMLClient>.NativeClassPtr, "client");
			NatMLClient.NativeFieldInfoPtr_PredictorSessions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatMLClient>.NativeClassPtr, "PredictorSessions");
			NatMLClient.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatMLClient>.NativeClassPtr, 100663609);
			NatMLClient.NativeMethodInfoPtr__ctor_Public_Void_IGraphClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatMLClient>.NativeClassPtr, 100663610);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00002833 File Offset: 0x00000A33
		public NatMLClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0000FEB0 File Offset: 0x0000E0B0
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x0000FED0 File Offset: 0x0000E0D0
		public unsafe static string field_Public_Static_String_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NatMLClient.NativeFieldInfoPtr_field_Public_Static_String_0, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NatMLClient.NativeFieldInfoPtr_field_Public_Static_String_0, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000FEE8 File Offset: 0x0000E0E8
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x0000FF1C File Offset: 0x0000E11C
		public unsafe UserService Users
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLClient.NativeFieldInfoPtr_Users);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UserService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLClient.NativeFieldInfoPtr_Users), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000FF44 File Offset: 0x0000E144
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000FF78 File Offset: 0x0000E178
		public unsafe PredictorService Predictors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLClient.NativeFieldInfoPtr_Predictors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictorService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLClient.NativeFieldInfoPtr_Predictors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000FFA0 File Offset: 0x0000E1A0
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x0000FFD4 File Offset: 0x0000E1D4
		public unsafe GraphService Graphs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLClient.NativeFieldInfoPtr_Graphs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLClient.NativeFieldInfoPtr_Graphs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000FFFC File Offset: 0x0000E1FC
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x00010030 File Offset: 0x0000E230
		public unsafe StorageService Storage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLClient.NativeFieldInfoPtr_Storage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StorageService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLClient.NativeFieldInfoPtr_Storage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00010058 File Offset: 0x0000E258
		// (set) Token: 0x060002EA RID: 746 RVA: 0x0001008C File Offset: 0x0000E28C
		public unsafe IGraphClient client
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLClient.NativeFieldInfoPtr_client);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGraphClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLClient.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002EB RID: 747 RVA: 0x000100B4 File Offset: 0x0000E2B4
		// (set) Token: 0x060002EC RID: 748 RVA: 0x000100E8 File Offset: 0x0000E2E8
		public unsafe PredictorSessionService PredictorSessions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLClient.NativeFieldInfoPtr_PredictorSessions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictorSessionService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLClient.NativeFieldInfoPtr_PredictorSessions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_String_0;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeFieldInfoPtr_Users;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeFieldInfoPtr_Predictors;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeFieldInfoPtr_Graphs;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeFieldInfoPtr_Storage;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeFieldInfoPtr_PredictorSessions;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IGraphClient_0;
	}
}
