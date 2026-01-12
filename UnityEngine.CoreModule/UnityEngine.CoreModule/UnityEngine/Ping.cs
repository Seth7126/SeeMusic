using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000AA4 RID: 2724
	public sealed class Ping
	{
		// Token: 0x06003708 RID: 14088 RVA: 0x000AFD81 File Offset: 0x000ADF81
		public override void Finalize()
		{
			this.DestroyPing();
		}

		// Token: 0x06003709 RID: 14089 RVA: 0x0000386C File Offset: 0x00001A6C
		public void DestroyPing()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600370A RID: 14090 RVA: 0x000AFD96 File Offset: 0x000ADF96
		public static void Internal_Destroy(IntPtr ptr)
		{
			Ping.Internal_DestroyDelegateField(ptr);
		}

		// Token: 0x0600370C RID: 14092 RVA: 0x000AFE00 File Offset: 0x000AE000
		public static IntPtr Internal_Create(string address)
		{
			return Ping.Internal_CreateDelegateField(IL2CPP.ManagedStringToIl2Cpp(address));
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x0600370D RID: 14093 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool isDone
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600370E RID: 14094 RVA: 0x000AFE15 File Offset: 0x000AE015
		public bool Internal_IsDone()
		{
			return Ping.Internal_IsDoneDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x0600370F RID: 14095 RVA: 0x000AFE27 File Offset: 0x000AE027
		public int time
		{
			get
			{
				return Ping.get_timeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06003710 RID: 14096 RVA: 0x000AFE3C File Offset: 0x000AE03C
		public string ip
		{
			get
			{
				IntPtr intPtr = Ping.get_ipDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0400246B RID: 9323
		private static readonly Ping.Internal_DestroyDelegate Internal_DestroyDelegateField = IL2CPP.ResolveICall<Ping.Internal_DestroyDelegate>("UnityEngine.Ping::Internal_Destroy");

		// Token: 0x0400246C RID: 9324
		private static readonly Ping.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<Ping.Internal_CreateDelegate>("UnityEngine.Ping::Internal_Create");

		// Token: 0x0400246D RID: 9325
		private static readonly Ping.Internal_IsDoneDelegate Internal_IsDoneDelegateField = IL2CPP.ResolveICall<Ping.Internal_IsDoneDelegate>("UnityEngine.Ping::Internal_IsDone");

		// Token: 0x0400246E RID: 9326
		private static readonly Ping.get_timeDelegate get_timeDelegateField = IL2CPP.ResolveICall<Ping.get_timeDelegate>("UnityEngine.Ping::get_time");

		// Token: 0x0400246F RID: 9327
		private static readonly Ping.get_ipDelegate get_ipDelegateField = IL2CPP.ResolveICall<Ping.get_ipDelegate>("UnityEngine.Ping::get_ip");

		// Token: 0x02000AA5 RID: 2725
		// (Invoke) Token: 0x06003712 RID: 14098
		private delegate void Internal_DestroyDelegate(IntPtr ptr);

		// Token: 0x02000AA6 RID: 2726
		// (Invoke) Token: 0x06003714 RID: 14100
		private delegate IntPtr Internal_CreateDelegate(IntPtr address);

		// Token: 0x02000AA7 RID: 2727
		// (Invoke) Token: 0x06003716 RID: 14102
		private delegate bool Internal_IsDoneDelegate(IntPtr @this);

		// Token: 0x02000AA8 RID: 2728
		// (Invoke) Token: 0x06003718 RID: 14104
		private delegate int get_timeDelegate(IntPtr @this);

		// Token: 0x02000AA9 RID: 2729
		// (Invoke) Token: 0x0600371A RID: 14106
		private delegate IntPtr get_ipDelegate(IntPtr @this);
	}
}
