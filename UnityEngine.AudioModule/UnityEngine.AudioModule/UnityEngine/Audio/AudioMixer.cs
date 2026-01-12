using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Audio
{
	// Token: 0x02000098 RID: 152
	public class AudioMixer : Object
	{
		// Token: 0x06000270 RID: 624 RVA: 0x0000782C File Offset: 0x00005A2C
		// Note: this type is marked as 'beforefieldinit'.
		static AudioMixer()
		{
			Il2CppClassPointerStore<AudioMixer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine.Audio", "AudioMixer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioMixer>.NativeClassPtr);
			AudioMixer.get_outputAudioMixerGroupDelegateField = IL2CPP.ResolveICall<AudioMixer.get_outputAudioMixerGroupDelegate>("UnityEngine.Audio.AudioMixer::get_outputAudioMixerGroup");
			AudioMixer.set_outputAudioMixerGroupDelegateField = IL2CPP.ResolveICall<AudioMixer.set_outputAudioMixerGroupDelegate>("UnityEngine.Audio.AudioMixer::set_outputAudioMixerGroup");
			AudioMixer.FindSnapshotDelegateField = IL2CPP.ResolveICall<AudioMixer.FindSnapshotDelegate>("UnityEngine.Audio.AudioMixer::FindSnapshot");
			AudioMixer.FindMatchingGroupsDelegateField = IL2CPP.ResolveICall<AudioMixer.FindMatchingGroupsDelegate>("UnityEngine.Audio.AudioMixer::FindMatchingGroups");
			AudioMixer.TransitionToSnapshotInternalDelegateField = IL2CPP.ResolveICall<AudioMixer.TransitionToSnapshotInternalDelegate>("UnityEngine.Audio.AudioMixer::TransitionToSnapshotInternal");
			AudioMixer.TransitionToSnapshotsDelegateField = IL2CPP.ResolveICall<AudioMixer.TransitionToSnapshotsDelegate>("UnityEngine.Audio.AudioMixer::TransitionToSnapshots");
			AudioMixer.get_updateModeDelegateField = IL2CPP.ResolveICall<AudioMixer.get_updateModeDelegate>("UnityEngine.Audio.AudioMixer::get_updateMode");
			AudioMixer.set_updateModeDelegateField = IL2CPP.ResolveICall<AudioMixer.set_updateModeDelegate>("UnityEngine.Audio.AudioMixer::set_updateMode");
			AudioMixer.SetFloatDelegateField = IL2CPP.ResolveICall<AudioMixer.SetFloatDelegate>("UnityEngine.Audio.AudioMixer::SetFloat");
			AudioMixer.ClearFloatDelegateField = IL2CPP.ResolveICall<AudioMixer.ClearFloatDelegate>("UnityEngine.Audio.AudioMixer::ClearFloat");
			AudioMixer.GetFloatDelegateField = IL2CPP.ResolveICall<AudioMixer.GetFloatDelegate>("UnityEngine.Audio.AudioMixer::GetFloat");
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000369A File Offset: 0x0000189A
		public AudioMixer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00007904 File Offset: 0x00005B04
		// (set) Token: 0x06000273 RID: 627 RVA: 0x00007939 File Offset: 0x00005B39
		public AudioMixerGroup outputAudioMixerGroup
		{
			get
			{
				IntPtr intPtr = AudioMixer.get_outputAudioMixerGroupDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioMixerGroup>(intPtr2) : null;
			}
			set
			{
				AudioMixer.set_outputAudioMixerGroupDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00007954 File Offset: 0x00005B54
		public AudioMixerSnapshot FindSnapshot(string name)
		{
			IntPtr intPtr = AudioMixer.FindSnapshotDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioMixerSnapshot>(intPtr2) : null;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00007994 File Offset: 0x00005B94
		public Il2CppReferenceArray<AudioMixerGroup> FindMatchingGroups(string subPath)
		{
			IntPtr intPtr = AudioMixer.FindMatchingGroupsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(subPath));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AudioMixerGroup>>(intPtr2) : null;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x000079D4 File Offset: 0x00005BD4
		public void TransitionToSnapshot(AudioMixerSnapshot snapshot, float timeToReach)
		{
			bool flag = snapshot == null;
			if (flag)
			{
				throw new ArgumentException("null Snapshot passed to AudioMixer.TransitionToSnapshot of AudioMixer '" + base.name + "'");
			}
			bool flag2 = snapshot.audioMixer != this;
			if (flag2)
			{
				Il2CppReferenceArray<string> il2CppReferenceArray = new Il2CppReferenceArray<string>(5L);
				il2CppReferenceArray[0] = "Snapshot '";
				il2CppReferenceArray[1] = snapshot.name;
				il2CppReferenceArray[2] = "' passed to AudioMixer.TransitionToSnapshot is not a snapshot from AudioMixer '";
				il2CppReferenceArray[3] = base.name;
				il2CppReferenceArray[4] = "'";
				throw new ArgumentException(string.Concat(il2CppReferenceArray));
			}
			this.TransitionToSnapshotInternal(snapshot, timeToReach);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00007A5D File Offset: 0x00005C5D
		public void TransitionToSnapshotInternal(AudioMixerSnapshot snapshot, float timeToReach)
		{
			AudioMixer.TransitionToSnapshotInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(snapshot), timeToReach);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00007A7C File Offset: 0x00005C7C
		public void TransitionToSnapshots(Il2CppReferenceArray<AudioMixerSnapshot> snapshots, Il2CppStructArray<float> weights, float timeToReach)
		{
			AudioMixer.TransitionToSnapshotsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(snapshots), IL2CPP.Il2CppObjectBaseToPtr(weights), timeToReach);
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00007AA4 File Offset: 0x00005CA4
		// (set) Token: 0x0600027A RID: 634 RVA: 0x00007AB6 File Offset: 0x00005CB6
		public AudioMixerUpdateMode updateMode
		{
			get
			{
				return AudioMixer.get_updateModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioMixer.set_updateModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00007ACC File Offset: 0x00005CCC
		public bool SetFloat(string name, float value)
		{
			return AudioMixer.SetFloatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name), value);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00007AEB File Offset: 0x00005CEB
		public bool ClearFloat(string name)
		{
			return AudioMixer.ClearFloatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00007B06 File Offset: 0x00005D06
		public bool GetFloat(string name, out float value)
		{
			return AudioMixer.GetFloatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name), out value);
		}

		// Token: 0x04000148 RID: 328
		private static readonly AudioMixer.get_outputAudioMixerGroupDelegate get_outputAudioMixerGroupDelegateField;

		// Token: 0x04000149 RID: 329
		private static readonly AudioMixer.set_outputAudioMixerGroupDelegate set_outputAudioMixerGroupDelegateField;

		// Token: 0x0400014A RID: 330
		private static readonly AudioMixer.FindSnapshotDelegate FindSnapshotDelegateField;

		// Token: 0x0400014B RID: 331
		private static readonly AudioMixer.FindMatchingGroupsDelegate FindMatchingGroupsDelegateField;

		// Token: 0x0400014C RID: 332
		private static readonly AudioMixer.TransitionToSnapshotInternalDelegate TransitionToSnapshotInternalDelegateField;

		// Token: 0x0400014D RID: 333
		private static readonly AudioMixer.TransitionToSnapshotsDelegate TransitionToSnapshotsDelegateField;

		// Token: 0x0400014E RID: 334
		private static readonly AudioMixer.get_updateModeDelegate get_updateModeDelegateField;

		// Token: 0x0400014F RID: 335
		private static readonly AudioMixer.set_updateModeDelegate set_updateModeDelegateField;

		// Token: 0x04000150 RID: 336
		private static readonly AudioMixer.SetFloatDelegate SetFloatDelegateField;

		// Token: 0x04000151 RID: 337
		private static readonly AudioMixer.ClearFloatDelegate ClearFloatDelegateField;

		// Token: 0x04000152 RID: 338
		private static readonly AudioMixer.GetFloatDelegate GetFloatDelegateField;

		// Token: 0x02000099 RID: 153
		// (Invoke) Token: 0x0600027F RID: 639
		private delegate IntPtr get_outputAudioMixerGroupDelegate(IntPtr @this);

		// Token: 0x0200009A RID: 154
		// (Invoke) Token: 0x06000281 RID: 641
		private delegate void set_outputAudioMixerGroupDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200009B RID: 155
		// (Invoke) Token: 0x06000283 RID: 643
		private delegate IntPtr FindSnapshotDelegate(IntPtr @this, IntPtr name);

		// Token: 0x0200009C RID: 156
		// (Invoke) Token: 0x06000285 RID: 645
		private delegate IntPtr FindMatchingGroupsDelegate(IntPtr @this, IntPtr subPath);

		// Token: 0x0200009D RID: 157
		// (Invoke) Token: 0x06000287 RID: 647
		private delegate void TransitionToSnapshotInternalDelegate(IntPtr @this, IntPtr snapshot, float timeToReach);

		// Token: 0x0200009E RID: 158
		// (Invoke) Token: 0x06000289 RID: 649
		private delegate void TransitionToSnapshotsDelegate(IntPtr @this, IntPtr snapshots, IntPtr weights, float timeToReach);

		// Token: 0x0200009F RID: 159
		// (Invoke) Token: 0x0600028B RID: 651
		private delegate AudioMixerUpdateMode get_updateModeDelegate(IntPtr @this);

		// Token: 0x020000A0 RID: 160
		// (Invoke) Token: 0x0600028D RID: 653
		private delegate void set_updateModeDelegate(IntPtr @this, AudioMixerUpdateMode value);

		// Token: 0x020000A1 RID: 161
		// (Invoke) Token: 0x0600028F RID: 655
		private delegate bool SetFloatDelegate(IntPtr @this, IntPtr name, float value);

		// Token: 0x020000A2 RID: 162
		// (Invoke) Token: 0x06000291 RID: 657
		private delegate bool ClearFloatDelegate(IntPtr @this, IntPtr name);

		// Token: 0x020000A3 RID: 163
		// (Invoke) Token: 0x06000293 RID: 659
		private delegate bool GetFloatDelegate(IntPtr @this, IntPtr name, [Out] IntPtr value);
	}
}
